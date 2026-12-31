using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Abilities;
using RimPiece.DevilFruits.Genes;
using RimPiece.DevilFruits.Zoan;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimPiece.DevilFruits.Enemies
{
    public static class EnemyFruitUser
    {
        // Kept for the Zoan forms, which run on the same stamina
        private const float StaminaReserve = 0.25f;

        private const float FightRange = 30f;
        private const int CalmDownTicks = 600;

        private const float BecomeBeastBeyond = 18f;
        private const float StayBeastBeyond = 6f;

        public static void Act(Pawn pawn, GeneDevilFruit fruit)
        {
            if (!pawn.Spawned || pawn.Downed || pawn.abilities == null || !EnemyPowers.ActsAlone(pawn)) return;

            var now = Find.TickManager.TicksGame;
            if (EnemyPowers.IsFighting(pawn, FightRange)) fruit.LastFightTick = now;

            if (now - fruit.LastFightTick > CalmDownTicks)
            {
                CurrentForm(pawn)?.Toggle();
                return;
            }

            var foe = EnemyPowers.TargetOf(pawn);
            if (foe == null || pawn.InMentalState) return;

            if (fruit.LastFightTick == now) ChooseForm(pawn, foe);
            UseBestAttack(pawn, fruit, foe);
        }

        private static AbilityForm CurrentForm(Pawn pawn)
        {
            var form = ZoanForms.Of(pawn);
            return form == null ? null : FormAbilities(pawn).FirstOrDefault(ability => ability.Form == form.def);
        }

        private static IEnumerable<AbilityForm> FormAbilities(Pawn pawn)
        {
            return pawn.abilities.abilities.OfType<AbilityForm>();
        }

        private static void ChooseForm(Pawn pawn, Pawn foe)
        {
            var forms = FormAbilities(pawn).Where(form => form.Extension != null && !form.Extension.awakened).ToList();
            if (forms.Count == 0 || forms.Any(form => form.Changing)) return;

            var wanted = forms.FirstOrDefault(form => form.Extension.beast == WantsBeast(pawn, foe)) ?? forms[0];
            if (!wanted.Active)
            {
                wanted.Toggle();
                return;
            }

            // The job of shooting goes on for a while after the weapon is gone
            if (wanted.Extension.beast && pawn.CurJobDef == JobDefOf.Wait_Combat) pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
        }

        private static bool WantsBeast(Pawn pawn, Pawn foe)
        {
            var form = ZoanForms.Of(pawn);
            var weapon = form?.StowedWeapon ?? pawn.equipment?.Primary;
            if (weapon == null || !weapon.def.IsMeleeWeapon) return true;

            return !foe.Position.InHorDistOf(pawn.Position, form?.Form.beast == true ? StayBeastBeyond : BecomeBeastBeyond);
        }

        private static void UseBestAttack(Pawn pawn, GeneDevilFruit fruit, Pawn foe)
        {
            if (pawn.CurJobDef?.abilityCasting == true) return;

            CompAbilityFruit best = null;
            var bestWorth = 0f;
            var bestTarget = LocalTargetInfo.Invalid;
            Verb farthest = null;
            foreach (var ability in pawn.abilities.abilities)
            {
                var attack = ability.CompOfType<CompAbilityFruit>();
                if (attack == null || fruit.Stamina.Current - attack.StaminaCost < fruit.Stamina.Max * StaminaReserve) continue;

                if (!attack.TargetsSelf && ability.CanCast.Accepted
                    && (farthest == null || ability.verb.EffectiveRange > farthest.EffectiveRange)) farthest = ability.verb;

                var target = attack.TargetsSelf ? pawn : foe;
                if (!EnemyPowers.CanCastAt(ability, target)) continue;

                var worth = attack.WorthForEnemy(foe);
                if (worth <= bestWorth) continue;

                best = attack;
                bestWorth = worth;
                bestTarget = target;
            }

            if (best != null) EnemyPowers.TryCast(pawn, best.parent, bestTarget);
            else if (farthest != null) ComeCloser(pawn, foe, farthest);
        }

        // Guns often reach farther than the fruit does, and the game is happy to shoot from there
        private static void ComeCloser(Pawn pawn, Pawn foe, Verb verb)
        {
            if (pawn.CurJobDef != JobDefOf.Wait_Combat || foe.Position.InHorDistOf(pawn.Position, verb.EffectiveRange)) return;

            var request = new CastPositionRequest
            {
                caster = pawn,
                target = foe,
                verb = verb,
                maxRangeFromTarget = verb.EffectiveRange,
                wantCoverFromTarget = true
            };
            if (!CastPositionFinder.TryFindCastPosition(request, out var cell) || cell == pawn.Position) return;

            var job = JobMaker.MakeJob(JobDefOf.Goto, cell);
            job.expiryInterval = CalmDownTicks;
            job.checkOverrideOnExpire = true;
            pawn.jobs.StartJob(job, JobCondition.InterruptForced);
        }
    }
}

using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        private const float DownedAwakenChance = 0.10f;
        private const float BadlyHurtAwakenChance = 0.05f;
        private const float BadlyHurtHealth = 0.6f;

        private const int BadlyHurtCooldownTicks = GenDate.TicksPerDay;

        private const int DownedByEnemyTicks = GenDate.TicksPerHour;

        private int _lastEnemyHitTick = -999999;
        private int _lastBadlyHurtRollTick = -999999;
        private bool _awakening;

        public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            base.PostPreApplyDamage(ref dinfo, out absorbed);
            if (IsEnemyHit(dinfo)) _lastEnemyHitTick = Find.TickManager.TicksGame;
        }

        public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostPostApplyDamage(dinfo, totalDamageDealt);
            if (totalDamageDealt <= 0f || !IsEnemyHit(dinfo) || !(parent is Pawn p)) return;
            if (p.Dead || p.Downed || p.health.summaryHealth.SummaryHealthPercent > BadlyHurtHealth) return;

            var now = Find.TickManager.TicksGame;
            if (now - _lastBadlyHurtRollTick < BadlyHurtCooldownTicks) return;

            _lastBadlyHurtRollTick = now;
            TryAwaken(p, BadlyHurtAwakenChance);
        }

        public override void Notify_Downed()
        {
            base.Notify_Downed();
            if (!(parent is Pawn p)) return;

            if (p.health.hediffSet.HasHediff(HediffDefOf.Anesthetic)) return;

            TurnOffToggles(p);
            if (Find.TickManager.TicksGame - _lastEnemyHitTick > DownedByEnemyTicks) return;

            TryAwaken(p, DownedAwakenChance);
            TryOutburst();
        }

        private bool IsEnemyHit(DamageInfo dinfo)
        {
            return dinfo.Instigator != null && dinfo.Def.harmsHealth && dinfo.Instigator.HostileTo(parent);
        }

        private void TryAwaken(Pawn p, float chance)
        {
            if (p.Dead || !p.IsColonist || p.DevelopmentalStage.Baby() || IsHakiUser) return;

            // The game is still in the middle of dealing damage, so the next Haki tick does the rest
            if (Rand.Chance(chance)) _awakening = true;
        }

        private void FinishAwakening(Pawn p)
        {
            _awakening = false;
            if (p.Dead || IsHakiUser) return;

            p.story.traits.GainTrait(new Trait(HakiUserTrait));
            UpdateAbilities(p, announceAwakening: false);

            Find.LetterStack.ReceiveLetter($"Haki awakened: {p.LabelShort}",
                $"Pushed to the edge of death, {p.LabelShort} refused to fall. Something deep inside has answered: {p.LabelShort} has awakened their Haki!",
                LetterDefOf.PositiveEvent, p);
        }

        private void ExposeAwakening()
        {
            Scribe_Values.Look(ref _lastEnemyHitTick, "lastEnemyHitTick", -999999);
            Scribe_Values.Look(ref _lastBadlyHurtRollTick, "lastBadlyHurtRollTick", -999999);
            Scribe_Values.Look(ref _awakening, "awakening", false);
        }
    }
}

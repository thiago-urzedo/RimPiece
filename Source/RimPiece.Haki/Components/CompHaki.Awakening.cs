using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    // Colonists without Haki have a small chance to awaken it when an enemy nearly kills them.
    public partial class CompHaki
    {
        private const float DownedAwakenChance = 0.10f;
        private const float BadlyHurtAwakenChance = 0.05f;
        private const float BadlyHurtHealth = 0.6f;

        // One roll a day for being badly hurt, or every further hit would roll again
        private const int BadlyHurtCooldownTicks = GenDate.TicksPerDay;

        // Falling this soon after an enemy's hit counts too, such as from blood loss
        private const int DownedByEnemyTicks = GenDate.TicksPerHour;

        private int _lastEnemyHitTick = -999999;
        private int _lastBadlyHurtRollTick = -999999;
        private bool _awakening;

        // Runs before the damage is dealt, so that a hit that downs the pawn is already counted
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

            // Put to sleep for surgery after the fight, not beaten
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

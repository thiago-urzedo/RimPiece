using RimWorld;
using Verse;
using Verse.Sound;

namespace RimPiece.Core.Abilities
{
    public class ToggleExtension : DefModExtension
    {
        public HediffDef hediff;
        public SoundDef soundOn;
    }

    public class AbilityToggle : Ability
    {
        // The game creates abilities through these two: the first when loading a save, the second when a pawn gains one
        public AbilityToggle(Pawn pawn) : base(pawn)
        {
        }

        public AbilityToggle(Pawn pawn, AbilityDef def) : base(pawn, def)
        {
        }

        protected ToggleExtension Settings => def.GetModExtension<ToggleExtension>();

        public virtual bool Active => pawn.health.hediffSet.HasHediff(Settings.hediff);

        public override AcceptanceReport CanCast => Active ? true : base.CanCast;

        public override bool GizmoDisabled(out string reason)
        {
            reason = null;
            return !Active && base.GizmoDisabled(out reason);
        }

        public virtual void TurnOn()
        {
            if (Active || !CanCast.Accepted) return;

            pawn.health.AddHediff(Settings.hediff);
            if (HasCooldown) StartCooldown(def.cooldownTicksRange.RandomInRange);
            if (pawn.Spawned) Settings.soundOn?.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
        }

        public virtual void TurnOff()
        {
            var hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Settings.hediff);
            if (hediff != null) pawn.health.RemoveHediff(hediff);
        }

        public virtual void Toggle()
        {
            if (Active) TurnOff();
            else TurnOn();
        }
    }
}

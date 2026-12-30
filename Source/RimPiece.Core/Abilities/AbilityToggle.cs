using RimWorld;
using Verse;
using Verse.Sound;

namespace RimPiece.Core.Abilities
{
    /// <summary>What an AbilityToggle does while it is on. Every AbilityDef that uses AbilityToggle needs one.</summary>
    public class ToggleExtension : DefModExtension
    {
        // The pawn has this hediff exactly while the ability is on
        public HediffDef hediff;
        public SoundDef soundOn;
    }

    /// <summary>
    /// An ability that is switched on and off. It is on while the pawn has its hediff, so there is nothing else to save.
    /// What it costs to keep it on, and when it has to stop, is up to the module that owns it.
    /// </summary>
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

        // Switching off is always allowed, even during the cooldown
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

        /// <summary>What a click on its button does.</summary>
        public virtual void Toggle()
        {
            if (Active) TurnOff();
            else TurnOn();
        }
    }
}

using RimPiece.Core.Energy;
using RimPiece.Haki.Components;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Abilities
{
    public abstract class CompAbilityHaki : CompAbilityEffect
    {
        protected Pawn User => parent.pawn;
        protected CompHaki Haki => User.GetComp<CompHaki>();

        protected abstract float CostFraction { get; }

        private EnergyPool Stamina => Haki?.Stamina;
        private float Cost => Stamina == null ? 0f : Stamina.Max * CostFraction;

        public override bool CanCast => WhyNot() == null;

        protected virtual string WhyNot()
        {
            return Stamina != null && Stamina.Current >= Cost ? null : $"Not enough stamina: needs {Cost:F0}";
        }

        public virtual bool IsWorthUsingOn(Pawn target)
        {
            return true;
        }

        protected virtual void Use(LocalTargetInfo target)
        {
        }

        public override bool GizmoDisabled(out string reason)
        {
            reason = WhyNot();
            return reason != null;
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            if (Stamina == null || !Stamina.TrySpend(Cost)) return;

            base.Apply(target, dest);
            Use(target);
        }

        public override string ExtraTooltipPart()
        {
            return $"Stamina cost: {Cost:F0}";
        }
    }
}

using RimPiece.Core.Energy;
using RimPiece.Haki.Components;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Abilities
{
    public class CompPropertiesKingsPressure : CompProperties_AbilityEffect
    {
        public CompPropertiesKingsPressure()
        {
            compClass = typeof(CompAbilityKingsPressure);
        }
    }

    public class CompAbilityKingsPressure : CompAbilityEffect
    {
        private CompHaki Haki => parent.pawn.GetComp<CompHaki>();
        private EnergyPool Stamina => Haki?.Stamina;

        // A share of the maximum, so it stays costly as the user's stamina grows
        private float Cost => Stamina == null ? 0f : Stamina.Max * CompHaki.PressureCostFraction;

        public override bool CanCast => Stamina != null && Stamina.Current >= Cost;

        public override bool GizmoDisabled(out string reason)
        {
            reason = CanCast ? null : $"Not enough stamina: needs {Cost:F0}";
            return reason != null;
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            if (Stamina == null || !Stamina.TrySpend(Cost)) return;

            // Plays the sound
            base.Apply(target, dest);
            Haki.ReleasePressure();
        }

        public override string ExtraTooltipPart()
        {
            return $"Stamina cost: {Cost:F0}";
        }

        public override void OnGizmoUpdate()
        {
            var pawn = parent.pawn;
            if (pawn.Spawned) GenDraw.DrawRadiusRing(pawn.Position, CompHaki.PressureRadius);
        }
    }
}

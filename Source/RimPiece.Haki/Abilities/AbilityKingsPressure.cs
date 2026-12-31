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

    public class CompAbilityKingsPressure : CompAbilityHaki
    {
        protected override float CostFraction => CompHaki.PressureCostFraction;

        protected override void Use(LocalTargetInfo target)
        {
            Haki.ReleasePressure();
        }

        public override void OnGizmoUpdate()
        {
            if (User.Spawned) GenDraw.DrawRadiusRing(User.Position, CompHaki.PressureRadius);
        }
    }
}

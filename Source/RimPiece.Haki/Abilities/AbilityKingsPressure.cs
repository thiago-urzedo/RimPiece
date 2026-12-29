using Verse;
using Ability = TaranMagicFramework.Ability;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Abilities
{
    public class AbilityKingsPressure : Ability
    {
        // A share of the maximum, so it stays costly as the user's stamina grows
        public override float EnergyCost =>
            abilityResource == null ? 0f : abilityResource.MaxEnergy * CompHaki.PressureCostFraction;

        public override void Start(bool consumeEnergy = true)
        {
            base.Start(consumeEnergy);
            pawn.GetComp<CompHaki>()?.ReleasePressure();
        }
    }
}

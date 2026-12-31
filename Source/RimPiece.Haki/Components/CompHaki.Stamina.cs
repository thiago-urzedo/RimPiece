using RimPiece.Core.Abilities;
using RimPiece.Core.Energy;
using RimPiece.Core.Powers;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        private const float ArmamentDrain = 1f;
        private const float FocusDrain = 5f;
        private const float InfusionDrain = 2.5f;
        private const float PassiveRegen = 2f;

        private EnergyPool _stamina;

        public EnergyPool Stamina
        {
            get
            {
                if (!IsHakiUser) return null;
                return _stamina ??= new EnergyPool((Pawn)parent, HakiDefOf.RimPieceMaxHaki);
            }
        }

        private void UpdateAbilities(Pawn p, bool announceAwakening = true)
        {
            if (p.abilities == null) return;

            var user = IsHakiUser;
            var conqueror = user && IsConqueror;

            PowerUtility.UpdateAbility(p, HakiDefOf.RimPieceArmamentToggle, user, announceAwakening ? "awakened their Haki!" : null);
            PowerUtility.UpdateAbility(p, HakiDefOf.RimPieceObservationToggle, user && ObservationLevel >= FutureSightLevel,
                "can now use Observation Focus!");
            PowerUtility.UpdateAbility(p, HakiDefOf.RimPieceConquerorBlast, conqueror && ConquerorLevel >= PressureLevel,
                "has awakened Conqueror's Haki!");
            PowerUtility.UpdateAbility(p, HakiDefOf.RimPieceInfusionToggle, conqueror && ConquerorLevel >= InfusionLevel,
                "mastered Conqueror's Infusion!");
            UpdateSignature(p, conqueror);
        }

        private void ManageEnergy(Pawn p)
        {
            var hediffSet = p.health.hediffSet;
            var drain = 0f;
            if (hediffSet.HasHediff(HakiDefOf.RimPieceArmamentHaki)) drain += ArmamentDrain;
            if (IsFocused) drain += FocusDrain;
            if (hediffSet.HasHediff(HakiDefOf.RimPieceConquerorInfusion)) drain += InfusionDrain;

            if (drain <= 0f)
            {
                Stamina.Refill(PassiveRegen);
                return;
            }

            var isPlayer = p.Faction != null && p.Faction.IsPlayer;

            if (!p.Drafted && isPlayer) TurnOffToggles(p);

            if (Stamina.TrySpend(drain)) return;

            Stamina.Empty();
            TurnOffToggles(p);
            if (!hediffSet.HasHediff(HakiDefOf.RimPieceHakiExhaustion))
            {
                hediffSet.AddDirect(HediffMaker.MakeHediff(HakiDefOf.RimPieceHakiExhaustion, p));
            }

            if (isPlayer) Messages.Message($"{p.LabelShort} ran out of Haki!", p, MessageTypeDefOf.NegativeEvent);
        }

        private static void TurnOffToggles(Pawn p)
        {
            if (p.abilities == null) return;

            TurnOff(p, HakiDefOf.RimPieceArmamentToggle);
            TurnOff(p, HakiDefOf.RimPieceObservationToggle);
            TurnOff(p, HakiDefOf.RimPieceInfusionToggle);
        }

        private static void TurnOff(Pawn p, AbilityDef def)
        {
            (p.abilities.GetAbility(def) as AbilityToggle)?.TurnOff();
        }

        private void ExposeStamina()
        {
            Scribe_Deep.Look(ref _stamina, "stamina", parent, HakiDefOf.RimPieceMaxHaki);
        }
    }
}

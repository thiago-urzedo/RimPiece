using RimPiece.Core.Abilities;
using RimPiece.Core.Energy;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    // Stamina, and which abilities the pawn can spend it on.
    public partial class CompHaki
    {
        // Per second
        private const float ArmamentDrain = 1f;
        private const float FocusDrain = 5f;
        private const float InfusionDrain = 2.5f;
        private const float PassiveRegen = 2f;

        private static readonly Color StaminaColor = new Color(0.45f, 0.12f, 0.16f);

        private EnergyPool _stamina;
        private EnergyGizmo _staminaBar;

        /// <summary>Null for pawns without Haki.</summary>
        public EnergyPool Stamina
        {
            get
            {
                if (!IsHakiUser) return null;
                return _stamina ??= new EnergyPool((Pawn)parent, HakiDefOf.RimPieceMaxHaki);
            }
        }

        private EnergyGizmo StaminaBar => _staminaBar ??= new EnergyGizmo(Stamina, "RimPieceHakiStamina".Translate(),
            "RimPieceHakiStaminaDesc".Translate(), StaminaColor);

        /// <summary>Gives and takes abilities, so they always match the pawn's trait, gene and levels.</summary>
        private void UpdateAbilities(Pawn p, bool announceAwakening = true)
        {
            if (p.abilities == null) return;

            var user = IsHakiUser;
            var conqueror = user && IsConqueror;

            UpdateAbility(p, HakiDefOf.RimPieceArmamentToggle, user, announceAwakening ? "awakened their Haki!" : null);
            UpdateAbility(p, HakiDefOf.RimPieceObservationToggle, user && _observationLevel >= FutureSightLevel,
                "can now use Observation Focus!");
            UpdateAbility(p, HakiDefOf.RimPieceConquerorBlast, conqueror && ConquerorLevel >= PressureLevel,
                "has awakened Conqueror's Haki!");
            UpdateAbility(p, HakiDefOf.RimPieceInfusionToggle, conqueror && ConquerorLevel >= InfusionLevel,
                "mastered Conqueror's Infusion!");
        }

        private static void UpdateAbility(Pawn p, AbilityDef def, bool wanted, string announcement)
        {
            var ability = p.abilities.GetAbility(def);
            if (wanted && ability == null)
            {
                p.abilities.GainAbility(def);
                if (announcement != null && p.Faction != null && p.Faction.IsPlayer)
                {
                    Messages.Message($"{p.LabelShort} {announcement}", p, MessageTypeDefOf.PositiveEvent);
                }
            }
            else if (!wanted && ability != null)
            {
                (ability as AbilityToggle)?.TurnOff();
                p.abilities.RemoveAbility(def);
            }
        }

        /// <summary>Drains stamina while a toggle is on, and refills it otherwise. Runs once a second.</summary>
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

            // Only the player drafts pawns; enemies go through UpdateEnemyPowers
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

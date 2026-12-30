using System.Collections.Generic;
using RimPiece.Core.Abilities;
using RimWorld;
using Verse;

namespace RimPiece.Core.Powers
{
    public static class PowerUtility
    {
        /// <summary>Every power the pawn has right now, in display order.</summary>
        public static List<IPower> PowersOf(Pawn pawn)
        {
            var powers = new List<IPower>();
            if (pawn == null) return powers;

            foreach (var comp in pawn.AllComps)
            {
                if (comp is IPower power && power.HasPower) powers.Add(power);
            }

            if (pawn.genes != null)
            {
                foreach (var gene in pawn.genes.GenesListForReading)
                {
                    if (gene is IPower power && power.HasPower) powers.Add(power);
                }
            }

            powers.SortBy(power => power.PowerOrder);
            return powers;
        }

        /// <summary>Gives or takes an ability, so that the pawn has it exactly when it is wanted. The announcement can be null.</summary>
        public static void UpdateAbility(Pawn p, AbilityDef def, bool wanted, string announcement)
        {
            if (p.abilities == null) return;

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
    }
}

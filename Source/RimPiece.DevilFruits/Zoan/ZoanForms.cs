using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public static class ZoanForms
    {
        /// <summary>The form the pawn is in, or null for the human form.</summary>
        public static HediffZoanForm Of(Pawn pawn)
        {
            var hediffs = pawn?.health?.hediffSet?.hediffs;
            if (hediffs == null) return null;

            // Also called while drawing, which runs on several threads, so it only reads
            for (var i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i] is HediffZoanForm form) return form;
            }

            return null;
        }

        public static bool IsBeast(Pawn pawn)
        {
            return Of(pawn)?.Form.beast == true;
        }

        /// <summary>Why the pawn can't be in any form but the human one, or null when it can.</summary>
        public static string WhyNot(Pawn pawn)
        {
            if (FruitUtility.FruitOf(pawn) == null) return "No Devil Fruit power";
            if (FruitUtility.InWater(pawn)) return "The sea takes away the fruit's power";
            if (pawn.Downed) return "Not possible while downed";
            return pawn.InBed() || !pawn.Awake() ? "Not possible while resting" : null;
        }

        public static void TurnHuman(Pawn pawn)
        {
            var form = Of(pawn);
            if (form != null) pawn.health.RemoveHediff(form);
        }
    }
}

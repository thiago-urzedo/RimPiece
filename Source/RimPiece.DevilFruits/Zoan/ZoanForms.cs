using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public static class ZoanForms
    {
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

        public static string WhyNot(Pawn pawn)
        {
            if (FruitUtility.FruitOf(pawn) == null) return "No Devil Fruit power";
            var powerless = FruitUtility.WhyPowerless(pawn);
            if (powerless != null) return powerless;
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

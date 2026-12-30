using System.Linq;
using HarmonyLib;
using RimWorld;

namespace RimPiece.DevilFruits.Patches
{
    [HarmonyPatch(typeof(Pawn_GeneTracker), nameof(Pawn_GeneTracker.ClearXenogenes))]
    public static class PatchKeepFruit
    {
        public static bool Prefix(Pawn_GeneTracker __instance)
        {
            if (!__instance.Xenogenes.Any(gene => FruitUtility.IsFruit(gene.def))) return true;

            foreach (var gene in __instance.Xenogenes.ToList())
            {
                if (!FruitUtility.IsFruit(gene.def)) __instance.RemoveGene(gene);
            }

            return false;
        }
    }
}

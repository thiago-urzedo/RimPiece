using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimPiece.DevilFruits.Patches
{
    /// <summary>Fruit users never go swimming for fun.</summary>
    [HarmonyPatch(typeof(JoyGiver_GoSwimming), nameof(JoyGiver_GoSwimming.TryGiveJob))]
    public static class PatchNoSwimming
    {
        public static bool Prefix(Pawn pawn, ref Job __result)
        {
            if (FruitUtility.FruitOf(pawn) == null) return true;

            __result = null;
            return false;
        }
    }
}

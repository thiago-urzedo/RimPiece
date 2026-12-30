using HarmonyLib;
using RimPiece.DevilFruits.Abilities;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    /// <summary>Animals that ate a dango can learn to guard and attack, even kinds that normally learn nothing.</summary>
    [HarmonyPatch(typeof(TrainableUtility), nameof(TrainableUtility.GetTrainability))]
    public static class PatchDangoTrainability
    {
        public static void Postfix(Pawn pawn, ref TrainabilityDef __result)
        {
            if (__result != null && __result.intelligenceOrder >= TrainabilityDefOf.Intermediate.intelligenceOrder) return;
            if (KibiDango.MadeSmarter(pawn)) __result = TrainabilityDefOf.Intermediate;
        }
    }

    /// <summary>The fruit user can be the master of their dango animals without the Animals skill for it.</summary>
    [HarmonyPatch(typeof(TrainableUtility), nameof(TrainableUtility.CanBeMaster))]
    public static class PatchDangoMaster
    {
        public static void Postfix(Pawn master, Pawn animal, bool checkSpawned, ref bool __result)
        {
            if (__result || master.IsPrisoner || (checkSpawned && !master.Spawned)) return;
            __result = KibiDango.ControlOf(animal)?.master == master;
        }
    }
}

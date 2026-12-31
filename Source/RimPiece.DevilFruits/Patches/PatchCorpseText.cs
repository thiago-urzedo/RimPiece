using HarmonyLib;
using RimPiece.DevilFruits.World;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    [HarmonyPatch(typeof(Corpse), nameof(Corpse.GetInspectString))]
    public static class PatchCorpseText
    {
        public static void Postfix(Corpse __instance, ref string __result)
        {
            var text = __instance.InnerPawn == null ? null : DevilFruitWorld.Current?.TimeLeftIn(__instance.InnerPawn);
            if (text != null) __result = __result.NullOrEmpty() ? text : __result.TrimEnd() + "\n" + text;
        }
    }
}

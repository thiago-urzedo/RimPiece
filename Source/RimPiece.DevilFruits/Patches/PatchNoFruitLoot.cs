using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimPiece.DevilFruits.Items;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    [HarmonyPatch(typeof(ThingSetMakerUtility), nameof(ThingSetMakerUtility.GetAllowedThingDefs))]
    public static class PatchNoFruitLoot
    {
        public static void Postfix(ref IEnumerable<ThingDef> __result)
        {
            __result = __result.Where(def => !IsFruit(def));
        }

        public static bool IsFruit(ThingDef def)
        {
            return def.thingClass != null && typeof(DevilFruit).IsAssignableFrom(def.thingClass);
        }
    }

    [HarmonyPatch(typeof(ThingSetMakerUtility), nameof(ThingSetMakerUtility.CanGenerate))]
    public static class PatchNoFruitFood
    {
        public static void Postfix(ThingDef thingDef, ref bool __result)
        {
            if (PatchNoFruitLoot.IsFruit(thingDef)) __result = false;
        }
    }
}

using HarmonyLib;
using RimPiece.Armory.SeaStone;
using Verse;

namespace RimPiece.Armory.Patches
{
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class PatchKairosekiHit
    {
        public static void Postfix(Thing __instance, DamageInfo dinfo, DamageWorker.DamageResult __result)
        {
            if (__instance is Pawn victim) KairosekiTouch.OnHit(victim, dinfo, __result);
        }
    }
}

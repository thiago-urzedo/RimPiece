using HarmonyLib;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    /// <summary>First, so that a hit that passes through does nothing else either, such as teaching the victim Haki.</summary>
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class PatchLogiaBody
    {
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Thing __instance, ref DamageInfo dinfo, ref DamageWorker.DamageResult __result)
        {
            if (!(__instance is Pawn victim) || !LogiaBody.Stops(victim, ref dinfo)) return true;

            __result = new DamageWorker.DamageResult();
            return false;
        }
    }

    /// <summary>A bullet that passed through doesn't slow the pawn down.</summary>
    [HarmonyPatch(typeof(StaggerHandler), nameof(StaggerHandler.Notify_BulletImpact))]
    public static class PatchLogiaStagger
    {
        public static bool Prefix(Pawn ___parent)
        {
            return !LogiaBody.JustPassedThrough(___parent);
        }
    }
}

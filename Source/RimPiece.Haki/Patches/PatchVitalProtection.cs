using HarmonyLib;
using RimWorld;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    [HarmonyPatch(typeof(DamageWorker_AddInjury), "GetExactPartFromDamageInfo")]
    public static class PatchVitalProtection
    {
        public static void Postfix(DamageInfo dinfo, Pawn pawn, ref BodyPartRecord __result)
        {
            if (__result == null || dinfo.HitPart != null || pawn.Dead) return;

            var tags = __result.def.tags;
            if (!tags.Contains(BodyPartTagDefOf.ConsciousnessSource) && !tags.Contains(BodyPartTagDefOf.BloodPumpingSource)) return;

            var haki = pawn.GetComp<CompHaki>();
            if (haki != null && haki.TrySaveVitals(dinfo))
            {
                __result = pawn.RaceProps.body.corePart;
            }
        }
    }
}

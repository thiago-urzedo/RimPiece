using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimPiece.Core.Rivals
{
    [HarmonyPatch(typeof(IncidentWorker_Raid), nameof(IncidentWorker_Raid.TryGenerateRaidInfo))]
    public static class PatchRivalArrival
    {
        public static void Prefix(IncidentWorker_Raid __instance, IncidentParms parms, bool debugTest)
        {
            if (__instance is IncidentWorker_RaidEnemy && !debugTest) RivalRaids.Begin(parms);
            else RivalRaids.Forget();
        }

        public static void Postfix(IncidentParms parms, List<Pawn> pawns, bool __result)
        {
            if (__result) RivalRaids.Arrive(parms, pawns);
        }

        public static void Finalizer(Exception __exception, bool __result)
        {
            if (__exception != null || !__result) RivalRaids.Forget();
        }
    }

    [HarmonyPatch(typeof(IncidentWorker_Raid), nameof(IncidentWorker_Raid.AdjustedRaidPoints))]
    public static class PatchRivalPoints
    {
        public static void Postfix(RaidStrategyDef raidStrategy, Faction faction, PawnGroupKindDef groupKind, ref float __result)
        {
            __result = RivalRaids.TakePoints(__result, raidStrategy.Worker.MinimumPoints(faction, groupKind) * 1.05f);
        }
    }

    [HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "GetLetterText")]
    public static class PatchRivalLetter
    {
        public static void Postfix(IncidentParms parms, ref string __result)
        {
            var rival = RivalRaids.LetterFor(parms);
            if (rival != null) __result += "\n\n" + rival;
            RivalRaids.Forget();
        }
    }
}

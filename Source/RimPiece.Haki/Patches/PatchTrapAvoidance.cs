using HarmonyLib;
using RimWorld;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    [HarmonyPatch(typeof(Building_Trap), "CheckSpring")]
    public class PatchTrapAvoidance
    {
        public static bool Prefix(Building_Trap __instance, Pawn p)
        {
            if (p == null || !p.Spawned || p.Dead || __instance.KnowsOfTrap(p)) return true;

            var haki = p.GetComp<CompHaki>();
            return haki == null || !haki.TryAvoidTrap(__instance);
        }
    }
}

using System;
using HarmonyLib;
using RimWorld;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    /// <summary>
    /// Shows a clash whenever an infused Conqueror swings at another one. It also happens when the swing misses or is
    /// dodged, because their Haki meets before their weapons do.
    /// </summary>
    [HarmonyPatch(typeof(Verb_MeleeAttack), "TryCastShot")]
    public static class PatchMeleeClash
    {
        public static bool IsClash { get; private set; }

        public static void Prefix(Verb_MeleeAttack __instance, LocalTargetInfo ___currentTarget)
        {
            IsClash = false;
            var attacker = __instance.CasterPawn;
            if (attacker == null || !attacker.Spawned || attacker.stances.FullBodyBusy) return;
            if (!(___currentTarget.Thing is Pawn rival) || !rival.Spawned || rival.Downed) return;

            var haki = attacker.GetComp<CompHaki>();
            var rivalHaki = rival.GetComp<CompHaki>();
            if (haki == null || rivalHaki == null || !haki.IsInfused || !rivalHaki.IsInfused) return;

            // Before the hit, which could kill the rival
            IsClash = true;
            CompHaki.ThrowClash(attacker, rival);
        }

        public static Exception Finalizer(Exception __exception)
        {
            IsClash = false;
            return __exception;
        }
    }
}

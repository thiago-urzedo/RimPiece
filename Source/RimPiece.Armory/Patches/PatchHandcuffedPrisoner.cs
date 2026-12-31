using System.Text;
using HarmonyLib;
using RimPiece.Armory.SeaStone;
using RimPiece.Core.Powers;
using RimWorld;
using Verse;

namespace RimPiece.Armory.Patches
{
    [HarmonyPatch(typeof(PrisonBreakUtility), nameof(PrisonBreakUtility.InitiatePrisonBreakMtbDays))]
    public static class PatchHandcuffedPrisonBreak
    {
        private const float IntervalFactor = 4f;

        public static void Postfix(Pawn pawn, StringBuilder sb, ref float __result)
        {
            if (__result <= 0f || Handcuffs.On(pawn) == null || Ryuo.IsKnownBy(pawn)) return;
            __result *= IntervalFactor;
            if (sb == null) return;
            sb.AppendLineIfNotEmpty();
            sb.Append($"  - Handcuffed: {IntervalFactor.ToStringPercent()}");
        }
    }

    [HarmonyPatch(typeof(GenGuest), "GuestRelease")]
    public static class PatchHandcuffsOnRelease
    {
        public static void Prefix(Pawn p)
        {
            Handcuffs.TakeOff(p);
        }
    }
}

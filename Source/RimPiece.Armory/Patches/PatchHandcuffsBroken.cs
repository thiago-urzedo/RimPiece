using HarmonyLib;
using RimPiece.Armory.SeaStone;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimPiece.Armory.Patches
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.Notify_PrisonBreakout))]
    public static class PatchHandcuffsInPrisonBreak
    {
        public static void Postfix(Pawn __instance)
        {
            Handcuffs.On(__instance)?.TryBreak();
        }
    }

    [HarmonyPatch(typeof(SlaveRebellionUtility), nameof(SlaveRebellionUtility.StartSlaveRebellion),
        new[] { typeof(Pawn), typeof(string), typeof(string), typeof(LetterDef), typeof(LookTargets), typeof(bool) },
        new[] { ArgumentType.Normal, ArgumentType.Out, ArgumentType.Out, ArgumentType.Out, ArgumentType.Out, ArgumentType.Normal })]
    public static class PatchHandcuffsInRebellion
    {
        public static void Postfix(bool __result, LookTargets lookTargets)
        {
            if (!__result || lookTargets?.targets == null) return;
            foreach (GlobalTargetInfo target in lookTargets.targets) Handcuffs.On(target.Thing as Pawn)?.TryBreak();
        }
    }
}

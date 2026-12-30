using HarmonyLib;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class PatchConquerorInfusion
    {
        public static void Prefix(Thing __instance, out TargetInfo __state)
        {
            __state = __instance is Pawn ? new TargetInfo(__instance.Position, __instance.Map, true) : TargetInfo.Invalid;
        }

        public static void Postfix(Thing __instance, DamageInfo dinfo, TargetInfo __state)
        {
            if (!(__instance is Pawn victim) || !(dinfo.Instigator is Pawn attacker) || attacker == victim) return;
            if (dinfo.Def == null || !dinfo.Def.harmsHealth) return;

            var haki = attacker.GetComp<CompHaki>();
            if (haki == null || !haki.IsInfused) return;

            var kind = PatchDamage.KindOf(dinfo, attacker, victim);
            if (kind == HitKind.Other) return;

            haki.CrushWill(victim, kind);
            // One melee strike can deal damage more than once, so PatchMeleeStrike does this for those
            if (kind == HitKind.Melee) return;

            haki.ThrowStrike(__state.Cell.ToVector3Shifted(), __state.Map, kind);
            haki.KnockOutNearby(__state.Cell, __state.Map, kind);
        }
    }
}

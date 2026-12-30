using HarmonyLib;
using RimPiece.DevilFruits.Zoan;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimPiece.DevilFruits.Patches
{
    /// <summary>Hitting enemies in a Zoan form trains the fruit.</summary>
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class PatchZoanXp
    {
        private const float XpFactor = 0.4f;

        // Worked out before the hit, because it could kill
        public static void Prefix(Thing __instance, DamageInfo dinfo, out float __state)
        {
            __state = 0f;
            if (!(__instance is Pawn victim) || !(dinfo.Instigator is Pawn user) || dinfo.Def == null) return;
            if (dinfo.Def.isRanged || dinfo.Def.isExplosive || dinfo.Def.armorCategory == null || ZoanForms.Of(user) == null) return;
            __state = FruitUtility.XpFor(user, victim) * XpFactor;
        }

        public static void Postfix(DamageInfo dinfo, DamageWorker.DamageResult __result, float __state)
        {
            if (__state > 0f && __result?.totalDamageDealt > 0f) FruitUtility.FruitOf(dinfo.Instigator as Pawn)?.GainXp(__state);
        }
    }

    /// <summary>A beast does no work by itself.</summary>
    [HarmonyPatch(typeof(JobGiver_Work), nameof(JobGiver_Work.TryIssueJobPackage))]
    public static class PatchBeastNoWork
    {
        public static bool Prefix(Pawn pawn, ref ThinkResult __result)
        {
            if (!ZoanForms.IsBeast(pawn)) return true;
            __result = ThinkResult.NoJob;
            return false;
        }
    }

    /// <summary>Nor when it is ordered to.</summary>
    [HarmonyPatch(typeof(FloatMenuOptionProvider), nameof(FloatMenuOptionProvider.SelectedPawnValid))]
    public static class PatchBeastNoWorkOrders
    {
        public static void Postfix(FloatMenuOptionProvider __instance, Pawn pawn, ref bool __result)
        {
            if (__result && __instance is FloatMenuOptionProvider_WorkGivers && ZoanForms.IsBeast(pawn)) __result = false;
        }
    }

    [HarmonyPatch(typeof(EquipmentUtility), nameof(EquipmentUtility.CanEquip),
        new[] { typeof(Thing), typeof(Pawn), typeof(string), typeof(bool) },
        new[] { ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Out, ArgumentType.Normal })]
    public static class PatchBeastNoWeapons
    {
        public static void Postfix(Thing thing, Pawn pawn, ref string cantReason, ref bool __result)
        {
            if (!__result || !thing.def.IsWeapon || !ZoanForms.IsBeast(pawn)) return;
            cantReason = "Not possible in animal form";
            __result = false;
        }
    }
}

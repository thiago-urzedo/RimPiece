using HarmonyLib;
using RimWorld;
using Verse;

namespace RimPiece.Armory.Patches
{
    public static class KairosekiCrafting
    {
        public const int SkillNeeded = 10;

        public static Pawn Crafter;

        public static bool CanWork(Pawn pawn)
        {
            return pawn.skills == null || pawn.skills.GetSkill(SkillDefOf.Crafting).Level >= SkillNeeded;
        }
    }

    [HarmonyPatch(typeof(WorkGiver_DoBill), "TryFindBestBillIngredients")]
    public static class PatchKairosekiCrafter
    {
        public static void Prefix(Pawn pawn)
        {
            KairosekiCrafting.Crafter = pawn;
        }

        public static void Finalizer()
        {
            KairosekiCrafting.Crafter = null;
        }
    }

    [HarmonyPatch(typeof(WorkGiver_DoBill), "IsUsableIngredient")]
    public static class PatchKairosekiIngredient
    {
        public static void Postfix(Thing t, ref bool __result)
        {
            if (!__result || t.def != ArmoryDefOf.RimPieceKairoseki || KairosekiCrafting.Crafter == null) return;
            __result = KairosekiCrafting.CanWork(KairosekiCrafting.Crafter);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimPiece.Haki.Components;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Patches
{
    // Replaces the game's own chance, which is 50% for one parent and always for two
    [HarmonyPatch(typeof(PregnancyUtility), nameof(PregnancyUtility.GetInheritedGenes),
        new[] { typeof(Pawn), typeof(Pawn), typeof(bool) },
        new[] { ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Out })]
    public static class PatchConquerorInheritance
    {
        private const float OneParentChance = 0.25f;
        private const float BothParentsChance = 0.5f;

        public static void Postfix(Pawn father, Pawn mother, List<GeneDef> __result)
        {
            __result.Remove(CompHaki.ConqGeneDef);

            var parents = (IsConqueror(father) ? 1 : 0) + (IsConqueror(mother) ? 1 : 0);
            if (parents == 0) return;
            if (Rand.Chance(parents == 1 ? OneParentChance : BothParentsChance)) __result.Add(CompHaki.ConqGeneDef);
        }

        private static bool IsConqueror(Pawn pawn)
        {
            return pawn?.genes?.HasEndogene(CompHaki.ConqGeneDef) == true;
        }
    }

    [HarmonyPatch]
    public static class PatchConquerorExtraction
    {
        public static MethodBase TargetMethod()
        {
            // A local function of Finish, which the compiler moves into a hidden class
            return typeof(Building_GeneExtractor).GetNestedTypes(AccessTools.all)
                .SelectMany(AccessTools.GetDeclaredMethods)
                .Single(method => method.Name.Contains("SelectionWeight"));
        }

        public static void Postfix(Gene g, ref float __result)
        {
            if (g.def == CompHaki.ConqGeneDef) __result = 0f;
        }
    }

    // Everything implanted is a xenogene, and a Conqueror is only ever born
    [HarmonyPatch(typeof(Pawn_GeneTracker), nameof(Pawn_GeneTracker.AddGene), typeof(GeneDef), typeof(bool))]
    public static class PatchConquerorImplant
    {
        public static bool Prefix(GeneDef geneDef, bool xenogene)
        {
            return !xenogene || geneDef != CompHaki.ConqGeneDef;
        }
    }

    [HarmonyPatch(typeof(GameComponent_PawnDuplicator), nameof(GameComponent_PawnDuplicator.Duplicate))]
    public static class PatchConquerorDuplicate
    {
        public static void Postfix(Pawn __result)
        {
            var gene = __result?.genes?.GetGene(CompHaki.ConqGeneDef);
            if (gene != null) __result.genes.RemoveGene(gene);
        }
    }

    [HarmonyPatch(typeof(GeneUtility), nameof(GeneUtility.GenesInOrder), MethodType.Getter)]
    public static class PatchConquerorXenotypeEditor
    {
        public static void Postfix(List<GeneDef> __result)
        {
            __result.Remove(CompHaki.ConqGeneDef);
        }
    }

    // Saves from before the gene was inheritable hold it as a xenogene
    [HarmonyPatch(typeof(Pawn_GeneTracker), nameof(Pawn_GeneTracker.ExposeData))]
    public static class PatchConquerorOldSaves
    {
        public static void Postfix(Pawn_GeneTracker __instance)
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit) return;

            var gene = __instance.Xenogenes.FirstOrDefault(entry => entry.def == CompHaki.ConqGeneDef);
            if (gene == null) return;

            __instance.Xenogenes.Remove(gene);
            if (!__instance.HasEndogene(gene.def)) __instance.Endogenes.Add(gene);
        }
    }
}

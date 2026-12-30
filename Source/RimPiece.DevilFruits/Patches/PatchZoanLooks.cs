using HarmonyLib;
using RimPiece.DevilFruits.Zoan;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    /// <summary>
    /// Draws a pawn in the form it has. The game's own way of drawing people stays in place, so that clothes, hats and wounds
    /// still show on the hybrid forms. These run on several threads, so they only read.
    /// </summary>
    public static class ZoanLooks
    {
        // Portraits have a fixed size, and the dead are human again
        public static ZoanFormExtension Of(Pawn pawn)
        {
            return pawn == null || pawn.Dead ? null : ZoanForms.Of(pawn)?.Form;
        }

        public static Graphic Graphic(string path)
        {
            return GraphicDatabase.Get<Graphic_Multi>(path, ShaderDatabase.Cutout, Vector2.one, Color.white);
        }
    }

    [HarmonyPatch(typeof(PawnRenderNode_Body), nameof(PawnRenderNode_Body.GraphicFor))]
    public static class PatchZoanBody
    {
        public static void Postfix(Pawn pawn, ref Graphic __result)
        {
            var form = ZoanLooks.Of(pawn);
            if (form?.bodyPath != null) __result = ZoanLooks.Graphic(form.bodyPath);
        }
    }

    [HarmonyPatch(typeof(PawnRenderNode_Head), nameof(PawnRenderNode_Head.GraphicFor))]
    public static class PatchZoanHead
    {
        public static void Postfix(Pawn pawn, ref Graphic __result)
        {
            var form = ZoanLooks.Of(pawn);
            if (form?.headPath != null && __result != null) __result = ZoanLooks.Graphic(form.headPath);
        }
    }

    /// <summary>Leaves out what doesn't belong on the form, such as a beard on a leopard's face.</summary>
    [HarmonyPatch(typeof(PawnRenderNode), nameof(PawnRenderNode.AppendRequests))]
    public static class PatchZoanParts
    {
        public static bool Prefix(PawnRenderNode __instance)
        {
            var ofForm = __instance.hediff is HediffZoanForm;
            var form = ZoanLooks.Of(__instance.tree.pawn);
            if (form == null) return !ofForm;
            if (ofForm) return true;

            if (form.beast)
            {
                return __instance.parent == null || __instance is PawnRenderNode_Body || __instance.Props is PawnRenderNodeProperties_Carried;
            }

            if (form.hidesHair && __instance is PawnRenderNode_Hair) return false;
            return !(__instance is PawnRenderNode_Beard || __instance is PawnRenderNode_Fur || __instance.Props is PawnRenderNodeProperties_Tattoo);
        }
    }

    /// <summary>Makes the whole pawn larger, with everything it wears.</summary>
    [HarmonyPatch(typeof(PawnRenderNodeWorker), nameof(PawnRenderNodeWorker.ScaleFor))]
    public static class PatchZoanScale
    {
        public static void Postfix(PawnRenderNode node, PawnDrawParms parms, ref Vector3 __result)
        {
            if (node.parent != null || parms.Portrait) return;

            var form = ZoanLooks.Of(parms.pawn);
            if (form == null) return;
            __result.x *= form.scale;
            __result.z *= form.scale;
        }
    }

    /// <summary>Zoomed out, the game draws people from small stored pictures, which would cut off the larger forms.</summary>
    [HarmonyPatch(typeof(PawnRenderer), "ParallelGetPreRenderResults")]
    public static class PatchZoanNoCache
    {
        public static void Prefix(Pawn ___pawn, ref bool disableCache)
        {
            if (ZoanLooks.Of(___pawn) != null) disableCache = true;
        }
    }
}

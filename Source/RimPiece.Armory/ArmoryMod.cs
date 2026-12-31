using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimPiece.Armory.SeaStone;
using RimPiece.Core.Powers;
using Verse;

namespace RimPiece.Armory
{
    [StaticConstructorOnStartup]
    public static class ArmoryMod
    {
        static ArmoryMod()
        {
            new Harmony("com.urzedo.rimpiece.armory").PatchAll(Assembly.GetExecutingAssembly());
            Kairoseki.HitCheck = KairosekiTouch.IsMadeOf;
            Kairoseki.GripCheck = KairosekiTouch.GripOn;
            Kairoseki.HakiCheck = KairosekiTouch.HakiFactor;
            CompKairosekiRounds.AddToWeapons();
            KeepOutOfNewBills();
            Log.Message("[Rim Piece] Armory module loaded.");
        }

        private static void KeepOutOfNewBills()
        {
            foreach (var recipe in DefDatabase<RecipeDef>.AllDefs.Where(recipe =>
                         recipe.defaultIngredientFilter != null && recipe.defaultIngredientFilter.Allows(ArmoryDefOf.RimPieceKairoseki)))
            {
                recipe.defaultIngredientFilter.SetAllow(ArmoryDefOf.RimPieceKairoseki, false);
            }
        }
    }
}

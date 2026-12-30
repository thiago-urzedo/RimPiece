using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    [HarmonyPatch(typeof(Xenogerm), nameof(Xenogerm.SetTargetPawn))]
    public static class PatchXenogermWarning
    {
        private static bool _confirmed;

        public static bool Prefix(Xenogerm __instance, Pawn newTarget)
        {
            if (_confirmed || __instance.GeneSet == null) return true;

            var implanted = __instance.GeneSet.GenesListForReading.Count(FruitUtility.IsFruit);
            if (implanted == 0 || implanted + FruitUtility.FruitsOf(newTarget).Count < 2) return true;

            Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                $"This would give {newTarget.LabelShort} more than one Devil Fruit. Nobody survives that: {newTarget.LabelShort} will explode.\n\nContinue anyway?",
                () =>
                {
                    _confirmed = true;
                    try
                    {
                        __instance.SetTargetPawn(newTarget);
                    }
                    finally
                    {
                        _confirmed = false;
                    }
                }, destructive: true));
            return false;
        }
    }
}

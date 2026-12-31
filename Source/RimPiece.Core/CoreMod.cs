using System.Reflection;
using HarmonyLib;
using RimPiece.Core.Powers;
using Verse;

namespace RimPiece.Core
{
    [StaticConstructorOnStartup]
    public static class CoreMod
    {
        static CoreMod()
        {
            Log.Message("[Rim Piece] Entering the Grand Line...");
            new Harmony("com.urzedo.rimpiece.core").PatchAll(Assembly.GetExecutingAssembly());
            HumanTabs.Add<ITabPowers>();
        }
    }
}

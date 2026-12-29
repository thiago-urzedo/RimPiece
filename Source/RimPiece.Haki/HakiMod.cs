using System.Reflection;
using HarmonyLib;
using Verse;
using RimPiece.Core;
using RimPiece.Haki.UI;

namespace RimPiece.Haki
{
    [StaticConstructorOnStartup]
    public static class HakiMod
    {
        static HakiMod()
        {
            var harmony = new Harmony("com.urzedo.rimpiece.haki");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            HumanTabs.Add<ITabPawnHaki>();
        }
    }
}

using System.Reflection;
using HarmonyLib;
using RimPiece.Core.Powers;
using RimPiece.Haki.Patches;
using Verse;

namespace RimPiece.Haki
{
    [StaticConstructorOnStartup]
    public static class HakiMod
    {
        static HakiMod()
        {
            var harmony = new Harmony("com.urzedo.rimpiece.haki");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            HakiHits.Check = PatchDamage.CarriesHaki;
            HakiHits.Strike = PatchMeleeStrike.Strike;
        }
    }
}

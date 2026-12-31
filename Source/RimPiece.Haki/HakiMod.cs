using System.Reflection;
using HarmonyLib;
using RimPiece.Core.Powers;
using RimPiece.Core.Rivals;
using RimPiece.Haki.Components;
using RimPiece.Haki.Patches;
using RimPiece.Haki.Rivals;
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
            Ryuo.KnowsCheck = CompHaki.KnowsRyuo;
            Ryuo.CanSpendCheck = CompHaki.HasStaminaFor;
            Ryuo.SpendCheck = CompHaki.SpendStaminaShare;
            HakiWill.Check = CompHaki.SelfControlOf;
            RivalRaids.Register(new HakiRival());
            RivalRaids.Register(new ConquerorRival());
        }
    }
}

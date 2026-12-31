using System.Reflection;
using HarmonyLib;
using RimPiece.Core.Powers;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits
{
    [StaticConstructorOnStartup]
    public static class DevilFruitsMod
    {
        static DevilFruitsMod()
        {
            new Harmony("com.urzedo.rimpiece.devilfruits").PatchAll(Assembly.GetExecutingAssembly());
            Kairoseki.FruitUserCheck = pawn => FruitUtility.FruitOf(pawn) != null;
            // The game made its list of loot before the patches were in place
            ThingSetMakerUtility.Reset();
        }
    }
}

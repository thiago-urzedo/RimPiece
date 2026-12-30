using System.Reflection;
using HarmonyLib;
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
            // The game made its list of loot before the patches were in place
            ThingSetMakerUtility.Reset();
        }
    }
}

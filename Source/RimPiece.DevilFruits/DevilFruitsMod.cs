using System.Reflection;
using HarmonyLib;
using RimPiece.Core.Powers;
using RimPiece.Core.Rivals;
using RimPiece.DevilFruits.Rivals;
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
            RivalRaids.Register(new FruitRival());
            // The game made its list of loot before the patches were in place
            ThingSetMakerUtility.Reset();
        }
    }
}

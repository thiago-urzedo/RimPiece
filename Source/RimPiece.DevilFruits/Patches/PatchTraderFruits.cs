using System.Collections.Generic;
using HarmonyLib;
using RimPiece.DevilFruits.Items;
using RimPiece.DevilFruits.World;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Patches
{
    // Other mods' traders may stock any item that can be sold
    [HarmonyPatch(typeof(ThingSetMaker_TraderStock), "Generate")]
    public static class PatchTraderFruits
    {
        public static void Postfix(List<Thing> outThings)
        {
            outThings.RemoveAll(thing => thing is DevilFruit && DevilFruitWorld.Current?.IsTracked(thing) != true);
        }
    }
}

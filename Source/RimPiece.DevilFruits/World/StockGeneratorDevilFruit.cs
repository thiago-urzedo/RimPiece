using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimPiece.DevilFruits.World
{
    public class StockGeneratorDevilFruit : StockGenerator
    {
        public float chance;

        public override IEnumerable<Thing> GenerateThings(PlanetTile forTile, Faction faction = null)
        {
            var fruit = Rand.Chance(chance) ? DevilFruitWorld.Current?.TakeFree() : null;
            if (fruit != null) yield return fruit;
        }

        public override bool HandlesThingDef(ThingDef thingDef)
        {
            return thingDef.HasModExtension<Defs.FruitItemExtension>();
        }
    }
}

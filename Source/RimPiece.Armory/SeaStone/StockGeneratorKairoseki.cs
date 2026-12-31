using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimPiece.Armory.SeaStone
{
    public class StockGeneratorKairoseki : StockGenerator
    {
        public float chance;

        public override IEnumerable<Thing> GenerateThings(PlanetTile forTile, Faction faction = null)
        {
            if (!Rand.Chance(chance)) yield break;

            var metal = ThingMaker.MakeThing(ArmoryDefOf.RimPieceKairoseki);
            metal.stackCount = countRange.RandomInRange;
            yield return metal;
        }

        public override bool HandlesThingDef(ThingDef thingDef)
        {
            return thingDef == ArmoryDefOf.RimPieceKairoseki || thingDef == ArmoryDefOf.RimPieceKairosekiRounds
                                                             || thingDef == ArmoryDefOf.RimPieceKairosekiHandcuffs;
        }
    }
}

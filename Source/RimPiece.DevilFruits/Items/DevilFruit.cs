using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using RimPiece.DevilFruits.World;
using UnityEngine;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Items
{
    public class DevilFruit : ThingWithComps
    {
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            DevilFruitWorld.Current?.Track(def, this);
        }

        protected override void PostIngested(Pawn ingester)
        {
            base.PostIngested(ingester);
            if (ingester?.genes == null || !ingester.RaceProps.Humanlike) return;

            var gene = def.GetModExtension<FruitItemExtension>()?.gene;
            if (gene == null)
            {
                Log.Error($"[Rim Piece] {def.defName} needs a FruitItemExtension with a gene.");
                return;
            }

            if (ingester.genes.AddGene(gene, xenogene: true) is GeneDevilFruit power)
            {
                power.MakeOriginal();
                DevilFruitWorld.Current?.Track(def, ingester);
            }

            if (ingester.needs?.food != null) ingester.needs.food.CurLevel = ingester.needs.food.MaxLevel;
            ingester.needs?.mood?.thoughts?.memories?.TryGainMemory(FruitDefOf.RimPieceAteDevilFruit);

            if (!ingester.Spawned) return;

            var type = gene.GetModExtension<FruitGeneExtension>().fruitType;
            MoteMaker.ThrowText(ingester.DrawPos, ingester.Map, $"{type} Power!", Color.cyan);
        }
    }
}

using RimPiece.DevilFruits.Defs;
using UnityEngine;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Items
{
    /// <summary>A Devil Fruit to eat. Which one it is comes from its FruitItemExtension; the gene does everything else.</summary>
    public class DevilFruit : ThingWithComps
    {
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

            // In the implanted genes, so children don't inherit it
            ingester.genes.AddGene(gene, xenogene: true);

            if (ingester.needs?.food != null) ingester.needs.food.CurLevel = ingester.needs.food.MaxLevel;
            ingester.needs?.mood?.thoughts?.memories?.TryGainMemory(FruitDefOf.RimPieceAteDevilFruit);

            // Nothing to draw on while travelling in a caravan
            if (!ingester.Spawned) return;

            var type = gene.GetModExtension<FruitGeneExtension>().fruitType;
            MoteMaker.ThrowText(ingester.DrawPos, ingester.Map, $"{type} Power!", Color.cyan);
        }
    }
}

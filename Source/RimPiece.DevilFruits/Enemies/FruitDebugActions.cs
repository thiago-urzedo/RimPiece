using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using Verse;

namespace RimPiece.DevilFruits.Enemies
{
    public static class FruitDebugActions
    {
        private static readonly int[] Levels = { 0, 8, 14, 19 };

        [DebugAction("Rim Piece", "Give fruit power to pawn...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static List<DebugActionNode> GiveFruit()
        {
            return FruitUtility.AllItems.Select(item => item.GetModExtension<FruitItemExtension>().gene)
                .Select(gene => new DebugActionNode(gene.LabelCap)
                {
                    childGetter = () => Levels.Select(level =>
                        new DebugActionNode($"Level {level}", DebugActionType.ToolMapForPawns, pawnAction: pawn => Give(pawn, gene, level))).ToList()
                }).ToList();
        }

        public static void Give(Pawn pawn, GeneDef gene, int level)
        {
            if (pawn.genes == null) return;

            foreach (var old in FruitUtility.FruitsOf(pawn)) pawn.genes.RemoveGene(old);
            (pawn.genes.AddGene(gene, xenogene: true) as GeneDevilFruit)?.StartAt(level);
        }
    }
}

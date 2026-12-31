using RimWorld;
using Verse;

namespace RimPiece.TestSetup
{
    public class ScenPartFruits : ScenPart
    {
        public override void PreMapGenerate()
        {
            GiveFruit(1, "RimPieceGeneMeraMera");
            GiveFruit(2, "RimPieceGeneNekoLeopard");
        }

        private static void GiveFruit(int index, string geneName)
        {
            var gene = DefDatabase<GeneDef>.GetNamedSilentFail(geneName);
            var pawns = Find.GameInitData.startingAndOptionalPawns;
            if (gene == null || pawns.Count <= index || pawns[index].genes == null) return;

            var fruit = pawns[index].genes.AddGene(gene, xenogene: true);
            fruit?.GetType().GetMethod("MakeOriginal")?.Invoke(fruit, null);
            Log.Message($"[Rim Piece Test] {pawns[index].LabelShort} starts with {gene.label}.");
        }
    }
}

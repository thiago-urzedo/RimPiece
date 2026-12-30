using RimWorld;
using Verse;

namespace RimPiece.TestSetup
{
    /// <summary>Gives the second starting colonist the Mera Mera no Mi power and the third the Leopard one, and drops one fruit of each kind next to the colonists.</summary>
    public class ScenPartFruits : ScenPart
    {
        private static readonly string[] SpareFruits = { "RimPieceFruitKibiKibi", "RimPieceFruitMeraMera", "RimPieceFruitNekoLeopard" };

        public override void PreMapGenerate()
        {
            GiveFruit(1, "RimPieceGeneMeraMera");
            GiveFruit(2, "RimPieceGeneNekoLeopard");
        }

        private static void GiveFruit(int index, string geneName)
        {
            // Null when the Devil Fruits module is off
            var gene = DefDatabase<GeneDef>.GetNamedSilentFail(geneName);
            var pawns = Find.GameInitData.startingAndOptionalPawns;
            if (gene == null || pawns.Count <= index || pawns[index].genes == null) return;

            pawns[index].genes.AddGene(gene, xenogene: true);
            Log.Message($"[Rim Piece Test] {pawns[index].LabelShort} starts with {gene.label}.");
        }

        public override void PostMapGenerate(Map map)
        {
            if (Find.GameInitData == null) return;

            foreach (var name in SpareFruits)
            {
                var fruit = DefDatabase<ThingDef>.GetNamedSilentFail(name);
                if (fruit != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(fruit), MapGenerator.PlayerStartSpot, map, ThingPlaceMode.Near);
            }
        }
    }
}

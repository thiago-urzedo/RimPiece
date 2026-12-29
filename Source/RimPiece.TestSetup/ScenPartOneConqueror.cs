using System.Linq;
using RimWorld;
using Verse;

namespace RimPiece.TestSetup
{
    /// <summary>Gives the first starting colonist the Conqueror's Will gene.</summary>
    public class ScenPartOneConqueror : ScenPart
    {
        // Runs before the colonists spawn, because Haki only looks for the gene when a pawn spawns
        public override void PreMapGenerate()
        {
            // Null when the Haki module is off
            var gene = DefDatabase<GeneDef>.GetNamedSilentFail("RimPieceConquerorsGene");
            var pawn = Find.GameInitData.startingAndOptionalPawns.FirstOrDefault();
            if (gene == null || pawn?.genes == null) return;

            if (!pawn.genes.HasActiveGene(gene))
            {
                pawn.genes.AddGene(gene, xenogene: true);
            }

            Log.Message($"[Rim Piece Test] {pawn.LabelShort} starts with {gene.label}.");
        }
    }
}

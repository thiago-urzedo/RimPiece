using Verse;
using RimWorld;

namespace RimPiece.DevilFruits.Genes
{
    /// <summary>The power of a Devil Fruit. Abilities go in the gene's own "abilities" list, which the game gives and takes by itself.</summary>
    public class GeneDevilFruit : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();

            if (pawn.Faction != null && pawn.Faction.IsPlayer)
            {
                Messages.Message($"{pawn.LabelShort} gained the {def.label}!", pawn, MessageTypeDefOf.PositiveEvent);
            }
        }
    }
}

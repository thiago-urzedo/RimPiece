using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Present while the Conqueror's Infusion toggle is on.</summary>
    public class HediffConquerorsHaki : HediffWithComps
    {
        public override UnityEngine.Color LabelColor => UnityEngine.Color.cyan;

        public override string TipStringExtra
        {
            get
            {
                var haki = pawn?.GetComp<CompHaki>();
                return haki == null ? base.TipStringExtra : base.TipStringExtra + haki.InfusionSummary().CapitalizeFirst();
            }
        }

        public override bool ShouldRemove => false;
    }
}

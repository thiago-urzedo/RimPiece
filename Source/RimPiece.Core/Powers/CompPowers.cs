using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.Core.Powers
{
    public class CompPropertiesPowers : CompProperties
    {
        public CompPropertiesPowers()
        {
            compClass = typeof(CompPowers);
        }
    }

    /// <summary>On every human. Shows the shared bar panel while the pawn has any power.</summary>
    public class CompPowers : ThingComp
    {
        private PowerBarsGizmo _bars;

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (var gizmo in base.CompGetGizmosExtra()) yield return gizmo;

            if (!(parent is Pawn pawn) || pawn.Faction != Faction.OfPlayer) yield break;

            var powers = PowerUtility.PowersOf(pawn);
            if (powers.Count == 0) yield break;

            _bars ??= new PowerBarsGizmo();
            _bars.Powers = powers;
            yield return _bars;
        }
    }
}

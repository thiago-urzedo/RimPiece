using Verse;
using System.Text;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Present while the Focus toggle is on.</summary>
    public class HediffObservationHaki : HediffWithComps
    {
        public override UnityEngine.Color LabelColor => UnityEngine.Color.cyan;
        
        public override string TipStringExtra
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append(base.TipStringExtra);

                var hakiComp = this.pawn?.GetComp<CompHaki>();
                if (hakiComp != null)
                {
                    sb.AppendLine($"Evade projectiles and blasts: {hakiComp.GetEvasionChance():P0}");
                    sb.AppendLine($"Protect vitals: {hakiComp.GetVitalSaveChance():P0}");
                    sb.AppendLine($"Melee dodge: +{hakiComp.GetDodgePoints():F0} points");
                    sb.AppendLine($"Melee and shooting accuracy: +{hakiComp.GetAccuracyPoints():F1} points");
                }
                return sb.ToString().TrimEnd();
            }
        }
        
        public override bool ShouldRemove => false;
    }
}

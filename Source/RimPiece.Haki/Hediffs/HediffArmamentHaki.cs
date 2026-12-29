using Verse;
using System.Text;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Present while the Hardening toggle is on.</summary>
    public class HediffArmamentHaki : HediffWithComps
    {
        public override UnityEngine.Color LabelColor => UnityEngine.Color.cyan;

        public override string TipStringExtra
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append(base.TipStringExtra);

                var haki = pawn?.GetComp<CompHaki>();
                if (haki != null)
                {
                    sb.AppendLine($"Damage: +{haki.GetDamageBonus():P0}");
                    sb.AppendLine($"Armor penetration: +{haki.GetPenetrationBonus():P0}");
                    sb.AppendLine($"Armor: +{haki.GetArmorBonus():P0}");
                    sb.AppendLine($"Damage taken: {haki.GetHardeningReduction():P0} less");
                }
                return sb.ToString().TrimEnd();
            }
        }

        public override bool ShouldRemove => false;
    }
}

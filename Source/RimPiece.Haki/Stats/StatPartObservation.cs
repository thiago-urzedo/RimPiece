using RimWorld;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Stats
{
    /// <summary>For stats that count in points, where 1 point is worth 1 level of the matching skill.</summary>
    public abstract class StatPartObservationPoints : StatPart
    {
        protected abstract float PointsFrom(CompHaki haki);

        public override void TransformValue(StatRequest req, ref float val)
        {
            val += Points(req);
        }

        public override string ExplanationPart(StatRequest req)
        {
            var points = Points(req);
            return points > 0f ? $"Observation Haki: +{points:F1}" : null;
        }

        private float Points(StatRequest req)
        {
            var haki = (req.Thing as Pawn)?.GetComp<CompHaki>();
            return haki == null ? 0f : PointsFrom(haki);
        }
    }

    public class StatPartObservationDodge : StatPartObservationPoints
    {
        protected override float PointsFrom(CompHaki haki) => haki.GetDodgePoints();
    }

    // Used by both melee hit chance and shooting accuracy
    public class StatPartObservationAccuracy : StatPartObservationPoints
    {
        protected override float PointsFrom(CompHaki haki) => haki.GetAccuracyPoints();
    }

    public class StatPartObservationAiming : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            val *= Factor(req);
        }

        public override string ExplanationPart(StatRequest req)
        {
            var factor = Factor(req);
            return factor < 1f ? $"Observation Haki: x{factor.ToStringPercent()}" : null;
        }

        private static float Factor(StatRequest req)
        {
            return (req.Thing as Pawn)?.GetComp<CompHaki>()?.GetAimDelayFactor() ?? 1f;
        }
    }
}

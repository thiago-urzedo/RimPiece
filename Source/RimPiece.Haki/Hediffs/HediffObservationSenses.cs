using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Shows the always-on Observation Haki in the Health tab. It only informs; the effects are in CompHaki.</summary>
    public class HediffObservationSenses : HediffWithComps
    {
        private CompHaki Haki => pawn?.GetComp<CompHaki>();

        public override UnityEngine.Color LabelColor =>
            Haki?.Awareness < 1f ? UnityEngine.Color.gray : UnityEngine.Color.cyan;

        public override string LabelInBrackets
        {
            get
            {
                var haki = Haki;
                if (haki == null) return base.LabelInBrackets;

                var label = $"level {haki.ObservationLevel}";
                var awareness = haki.Awareness;
                if (awareness <= 0f) label += ", off";
                else if (awareness < 1f) label += ", dulled";
                else if (haki.IsFocused) label += ", focused";
                return label;
            }
        }

        public override string Description
        {
            get
            {
                var level = Haki?.ObservationLevel ?? 0;
                if (level < CompHaki.EvasionLevel) return "Heightened Senses: the user feels threats before they happen.";
                if (level < CompHaki.PresenceSenseLevel) return "Predictive Movement: the user reads intent and evades incoming shots.";
                if (level < CompHaki.FutureSightLevel) return "Sense of Presence: the user feels enemies nearby, even those hidden from sight.";
                return "Future Sight: the user sees moments ahead, and moves before the harm is done.";
            }
        }

        public override string TipStringExtra
        {
            get
            {
                var haki = Haki;
                if (haki == null) return base.TipStringExtra;

                var progress = haki.ObservationLevel >= haki.GetMaxLevel()
                    ? "MAX"
                    : $"{haki.ObservationXp:F0} / {haki.ObservationMaxXp:F0}";
                return $"{base.TipStringExtra}XP: {progress}\n{haki.ObservationSummary()}";
            }
        }

        // CompHaki adds and removes this
        public override bool ShouldRemove => false;
    }
}

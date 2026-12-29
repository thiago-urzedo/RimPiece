using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Shows Conqueror's Haki in the Health tab. It only informs; the effects are in CompHaki.</summary>
    public class HediffConquerorWill : HediffWithComps
    {
        private CompHaki Haki => pawn?.GetComp<CompHaki>();

        public override UnityEngine.Color LabelColor =>
            Haki?.Awareness <= 0f ? UnityEngine.Color.gray : UnityEngine.Color.cyan;

        public override string LabelInBrackets
        {
            get
            {
                var haki = Haki;
                if (haki == null) return base.LabelInBrackets;

                var label = $"combined level {haki.ConquerorLevel}";
                if (haki.ConquerorLevel < CompHaki.PressureLevel) label += ", dormant";
                else if (haki.IsInfused) label += ", infused";
                return label;
            }
        }

        public override string Description
        {
            get
            {
                var level = Haki?.ConquerorLevel ?? 0;
                if (level < CompHaki.PressureLevel) return "Dormant will: the disposition of a king, still asleep. It may burst out when the user is brought down.";
                if (level < CompHaki.ControlLevel) return "King's Pressure: the user's will crushes the weak, but they can't yet choose whom it touches.";
                if (level < CompHaki.InfusionLevel) return "Control: the user directs their will at their enemies, and beasts yield to it. It has grown so strong that weak-willed friends may still faint.";
                return "Conqueror's Infusion: the user can coat body and blows in their will, as only a handful ever could.";
            }
        }

        public override string TipStringExtra
        {
            get
            {
                var haki = Haki;
                return haki == null ? base.TipStringExtra : base.TipStringExtra + haki.ConquerorSummary();
            }
        }

        // CompHaki adds and removes this
        public override bool ShouldRemove => false;
    }
}

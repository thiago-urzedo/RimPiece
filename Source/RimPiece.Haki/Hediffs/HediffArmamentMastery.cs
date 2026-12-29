using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Hediffs
{
    /// <summary>Shows Armament Haki in the Health tab. It only informs; the effects are in CompHaki.</summary>
    public class HediffArmamentMastery : HediffWithComps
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

                var label = $"level {haki.ArmamentLevel}";
                var awareness = haki.Awareness;
                if (awareness <= 0f) label += ", off";
                else if (haki.IsHardened) label += ", hardened";
                else if (awareness < 1f) label += ", dulled";
                return label;
            }
        }

        public override string Description
        {
            get
            {
                var level = Haki?.ArmamentLevel ?? 0;
                if (level < CompHaki.EmissionLevel) return "Hardening: willpower worn like an invisible armor, and hardened at will into black, iron-like skin and weapons.";
                if (level < CompHaki.RyuoLevel) return "Emission: Haki bursts out of each blow, throwing enemies back.";
                if (level < CompHaki.InternalDestructionLevel) return "Ryuo: Haki flows into the target, passing straight through armor.";
                return "Internal Destruction: Haki enters the target and destroys it from the inside.";
            }
        }

        public override string TipStringExtra
        {
            get
            {
                var haki = Haki;
                if (haki == null) return base.TipStringExtra;

                var progress = haki.ArmamentLevel >= haki.GetMaxLevel()
                    ? "MAX"
                    : $"{haki.ArmamentXp:F0} / {haki.ArmamentMaxXp:F0}";
                return $"{base.TipStringExtra}XP: {progress}\n{haki.ArmamentSummary()}";
            }
        }

        // CompHaki adds and removes this
        public override bool ShouldRemove => false;
    }
}

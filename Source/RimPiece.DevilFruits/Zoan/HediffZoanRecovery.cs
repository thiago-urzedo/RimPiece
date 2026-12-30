using System.Text;
using RimPiece.Core.Abilities;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public class HediffZoanRecovery : Hediff
    {
        private const float SecondsPerHour = 2500f / 60f;

        public override string LabelInBrackets
        {
            get
            {
                var healing = HealingNow;
                return healing > 0f ? $"{healing:0.##} per second" : "resting";
            }
        }

        private float HealingNow
        {
            get
            {
                var form = ZoanForms.Of(pawn)?.Form;
                return form != null && FruitUtility.FruitOf(pawn)?.Level >= form.healFromLevel ? form.healPerSecond : 0f;
            }
        }

        public override string TipStringExtra
        {
            get
            {
                var text = new StringBuilder(base.TipStringExtra);
                var fruit = FruitUtility.FruitOf(pawn);
                if (fruit == null) return text.ToString();

                text.AppendLine("Damage healed, on top of normal healing:");
                foreach (var entry in fruit.Fruit.abilities)
                {
                    var hediff = entry.ability.GetModExtension<ToggleExtension>()?.hediff;
                    var form = hediff?.GetModExtension<ZoanFormExtension>();
                    if (form == null) continue;

                    text.Append($"  - {entry.ability.LabelCap}: ");
                    text.Append(form.healPerSecond > 0f
                        ? $"{form.healPerSecond:0.##} per second ({form.healPerSecond * SecondsPerHour:F0} per hour)"
                        : "none");
                    if (fruit.Level < entry.level) text.Append($", unlocks at level {entry.level}");
                    text.AppendLine();
                }

                text.Append(HealingNow > 0f ? "Working now." : "Not working now: change into one of the forms above that heals.");
                return text.ToString();
            }
        }
    }
}

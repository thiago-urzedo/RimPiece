using RimPiece.DevilFruits.Genes;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    public class CompPropertiesAbilityFruit : CompProperties_AbilityEffect
    {
        public float staminaCost;
    }

    /// <summary>
    /// Base for the effects of fruit abilities. It blocks them in water and without stamina, takes the cost,
    /// and gives the XP that the effect returns.
    /// </summary>
    public abstract class CompAbilityFruit : CompAbilityEffect
    {
        protected Pawn User => parent.pawn;
        protected GeneDevilFruit Fruit => FruitUtility.FruitOf(parent.pawn);
        protected virtual float Cost => ((CompPropertiesAbilityFruit)props).staminaCost;

        public override bool CanCast => WhyNot() == null;

        public override bool GizmoDisabled(out string reason)
        {
            reason = WhyNot();
            return reason != null;
        }

        /// <summary>Why the ability can't be used now, or null when it can.</summary>
        protected virtual string WhyNot()
        {
            var fruit = Fruit;
            if (fruit == null) return "No Devil Fruit power";
            if (FruitUtility.InWater(User)) return "The sea takes away the fruit's power";
            return fruit.Stamina.Current < Cost ? $"Not enough fruit stamina: needs {Cost:F0}" : null;
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            // Checked again, because things can change while the ability is being cast
            if (WhyNot() != null) return;

            base.Apply(target, dest);
            Fruit.GainXp(Use(target));
        }

        /// <summary>Does the effect, pays for it, and returns the XP it is worth: 0 when it affected nothing, 100 at most.</summary>
        protected abstract float Use(LocalTargetInfo target);

        public override string ExtraTooltipPart()
        {
            return Cost > 0f ? $"Stamina cost: {Cost:F0}" : null;
        }
    }
}

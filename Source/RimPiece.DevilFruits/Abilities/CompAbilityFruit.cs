using RimPiece.DevilFruits.Genes;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    public class CompPropertiesAbilityFruit : CompProperties_AbilityEffect
    {
        public float staminaCost;
    }

    public abstract class CompAbilityFruit : CompAbilityEffect
    {
        protected Pawn User => parent.pawn;
        protected GeneDevilFruit Fruit => FruitUtility.FruitOf(parent.pawn);
        protected virtual float Cost => ((CompPropertiesAbilityFruit)props).staminaCost;

        public float StaminaCost => Cost;
        public bool TargetsSelf => !parent.def.targetRequired;

        // Roughly the damage an enemy can expect from using this now, or 0 if it's a bad idea
        public virtual float WorthForEnemy(Pawn foe)
        {
            return 0f;
        }

        public override bool CanCast => WhyNot() == null;

        public override bool GizmoDisabled(out string reason)
        {
            reason = WhyNot();
            return reason != null;
        }

        protected virtual string WhyNot()
        {
            var fruit = Fruit;
            if (fruit == null) return "No Devil Fruit power";
            var powerless = FruitUtility.WhyPowerless(User);
            if (powerless != null) return powerless;
            return fruit.Stamina.Current < Cost ? $"Not enough fruit stamina: needs {Cost:F0}" : null;
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            if (WhyNot() != null) return;

            base.Apply(target, dest);
            Fruit.GainXp(Use(target));
        }

        protected abstract float Use(LocalTargetInfo target);

        public override string ExtraTooltipPart()
        {
            return Cost > 0f ? $"Stamina cost: {Cost:F0}" : null;
        }
    }
}

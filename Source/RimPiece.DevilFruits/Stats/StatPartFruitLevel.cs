using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Stats
{
    /// <summary>Fruit stamina grows with the fruit's level.</summary>
    public class StatPartFruitLevel : StatPart
    {
        public float perLevel = 20f;

        public override void TransformValue(StatRequest req, ref float val)
        {
            val += Bonus(req);
        }

        public override string ExplanationPart(StatRequest req)
        {
            var bonus = Bonus(req);
            return bonus > 0f ? $"Devil Fruit level: +{bonus:F0}" : null;
        }

        private float Bonus(StatRequest req)
        {
            var fruit = req.HasThing ? FruitUtility.FruitOf(req.Thing as Pawn) : null;
            return fruit == null ? 0f : fruit.Level * perLevel;
        }
    }
}

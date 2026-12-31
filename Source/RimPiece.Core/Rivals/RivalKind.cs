using UnityEngine;
using Verse;

namespace RimPiece.Core.Rivals
{
    public abstract class RivalKind
    {
        public abstract string Label { get; }
        public abstract float MinPoints { get; }
        public abstract float Weight { get; }
        public abstract float RaidPointsShare { get; }

        public virtual bool Available => true;

        // Whether one rival can have this power together with those of other modules
        public virtual bool CanCombine => false;

        // From 0 in the smallest raids with rivals to 1 in the biggest
        public abstract void Empower(Pawn pawn, float strength);

        public abstract bool IsRival(Pawn pawn);

        public abstract string Describe(Pawn pawn);

        public virtual bool CanBe(Pawn pawn)
        {
            return pawn.RaceProps.Humanlike && pawn.story != null && pawn.genes != null && pawn.skills != null
                   && !pawn.IsMutant && !pawn.IsSlave && pawn.DevelopmentalStage.Adult()
                   && !pawn.WorkTagIsDisabled(WorkTags.Violent);
        }

        protected static int LevelFor(IntRange levels, float strength)
        {
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(levels.min, levels.max, strength)) + Rand.RangeInclusive(-1, 1), levels.min, levels.max);
        }
    }
}

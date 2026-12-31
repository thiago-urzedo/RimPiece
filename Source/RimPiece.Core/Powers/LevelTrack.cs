using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    public class LevelTrack
    {
        public const int MaxLevel = 20;

        private const float LevelScalingMultiplier = 2f;

        private int _level;
        private float _xp;

        public int Level => _level;
        public float Xp => _xp;
        public float MaxXp => XpToNextLevel(_level);
        public int Highest { get; set; } = MaxLevel;
        public bool IsMax => _level >= Highest;

        public static float XpToNextLevel(int level)
        {
            return Mathf.Min((level + 1) * 100f, 3000f);
        }

        public int Gain(float rawInput)
        {
            if (rawInput <= 0 || IsMax) return 0;

            var effectiveInput = Mathf.Clamp(rawInput, 0f, 100f);
            var levelPenalty = 1f - _level / 25f;
            return Add(effectiveInput * levelPenalty * LevelScalingMultiplier);
        }

        public int Add(float amount)
        {
            if (amount <= 0) return 0;

            _xp += amount;
            var gained = 0;
            while (_xp >= MaxXp && !IsMax)
            {
                _xp -= MaxXp;
                _level++;
                gained++;
            }

            if (IsMax) _xp = 0;
            return gained;
        }

        public void Set(int level, float xp)
        {
            _level = Mathf.Clamp(level, 0, Highest);
            _xp = xp;
        }

        public void Expose(string levelKey, string xpKey)
        {
            Scribe_Values.Look(ref _level, levelKey, 0);
            Scribe_Values.Look(ref _xp, xpKey, 0f);
        }
    }
}

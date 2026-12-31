using System;
using Verse;

namespace RimPiece.Core.Powers
{
    public static class Kairoseki
    {
        public static Func<Pawn, bool> FruitUserCheck;
        public static Func<DamageInfo, bool> HitCheck;
        public static Func<Pawn, float> GripCheck;
        public static Func<Pawn, float> HakiCheck;

        public static bool IsFruitUser(Pawn pawn)
        {
            return FruitUserCheck != null && FruitUserCheck(pawn);
        }

        public static bool IsMadeOf(DamageInfo dinfo)
        {
            return HitCheck != null && HitCheck(dinfo);
        }

        // From 0 (untouched) to 1 (the Devil Fruit is shut off)
        public static float GripOn(Pawn pawn)
        {
            return GripCheck?.Invoke(pawn) ?? 0f;
        }

        public static bool ShutsOff(Pawn pawn)
        {
            return GripOn(pawn) >= 1f;
        }

        public static float HakiFactor(Pawn pawn)
        {
            return HakiCheck?.Invoke(pawn) ?? 1f;
        }
    }
}

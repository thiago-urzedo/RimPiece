using System;
using Verse;

namespace RimPiece.Core.Powers
{
    public static class Ryuo
    {
        public static Func<Pawn, bool> KnowsCheck;

        // The number is the share of the pawn's maximum Haki stamina
        public static Func<Pawn, float, bool> CanSpendCheck;
        public static Func<Pawn, float, bool> SpendCheck;

        public static bool IsKnownBy(Pawn pawn)
        {
            return KnowsCheck != null && KnowsCheck(pawn);
        }

        public static bool CanUse(Pawn pawn, float staminaShare)
        {
            return IsKnownBy(pawn) && CanSpendCheck != null && CanSpendCheck(pawn, staminaShare);
        }

        public static bool TryUse(Pawn pawn, float staminaShare)
        {
            return CanUse(pawn, staminaShare) && SpendCheck != null && SpendCheck(pawn, staminaShare);
        }
    }
}

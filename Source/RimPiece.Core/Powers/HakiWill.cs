using System;
using Verse;

namespace RimPiece.Core.Powers
{
    public static class HakiWill
    {
        public static Func<Pawn, float> Check;

        // From 0 (no Haki, or no Haki module) to 1 (a will that nothing can overwhelm)
        public static float Of(Pawn pawn)
        {
            return Check?.Invoke(pawn) ?? 0f;
        }
    }
}

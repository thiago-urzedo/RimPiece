using RimWorld;
using Verse;

namespace RimPiece.Armory
{
    [DefOf]
    public static class ArmoryDefOf
    {
        public static ThingDef RimPieceKairoseki;
        public static ThingDef RimPieceKairosekiRounds;
        public static ThingDef RimPieceKairosekiHandcuffs;
        public static HediffDef RimPieceKairosekiTouch;
        public static HediffDef RimPieceHandcuffed;
        public static JobDef RimPiecePutHandcuffs;
        public static JobDef RimPieceTakeHandcuffs;
        public static JobDef RimPieceLoadKairosekiRounds;

        static ArmoryDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ArmoryDefOf));
        }
    }
}

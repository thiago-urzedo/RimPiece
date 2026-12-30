using RimWorld;
using Verse;

namespace RimPiece.DevilFruits
{
    [DefOf]
    public static class FruitDefOf
    {
        public static StatDef RimPieceMaxFruit;
        public static HediffDef RimPieceCurseOfTheSea;
        public static ThoughtDef RimPieceAteDevilFruit;
        public static HediffDef RimPieceKibiDangoControl;
        public static HediffDef RimPieceKibiDangoLoyalty;
        public static HediffDef RimPieceKibiRally;
        public static ThingDef RimPieceWallFlames;
        public static HediffDef RimPieceFireflies;
        public static FleckDef RimPieceFirefly;
        public static HediffDef RimPieceMaulWound;
        public static DamageDef RimPieceMaul;
        public static FleckDef RimPieceDarkFlame;

        static FruitDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FruitDefOf));
        }
    }
}

using RimWorld;
using Verse;

namespace RimPiece.Haki
{
    [DefOf]
    public static class HakiDefOf
    {
        public static HediffDef RimPieceObservationSenses;
        public static HediffDef RimPieceObservationHaki;
        public static HediffDef RimPieceArmamentMastery;
        public static HediffDef RimPieceArmamentHaki;
        public static HediffDef RimPieceConquerorWill;
        public static HediffDef RimPieceConquerorInfusion;
        public static HediffDef RimPieceOverwhelmed;
        public static HediffDef RimPieceFainted;
        public static ThingDef RimPieceClash;
        public static ThingDef RimPieceInfusedStrike;
        public static ThingDef RimPiecePressure;
        public static ThingDef RimPieceRaimeiHakkeFlash;
        public static ThingDef RimPieceGalaxyImpactBlast;
        public static ThingDef RimPieceKamusariSlash;
        public static FleckDef RimPieceClashArc;
        public static FleckDef RimPieceClashWave;
        public static FleckDef RimPieceClashCrescent;
        public static FleckDef RimPieceClashCrackle;
        public static FleckDef RimPieceClashStar;
        public static FleckDef RimPieceClashGlow;
        public static FleckDef RimPieceClashRing;
        public static FleckDef RimPieceClashDust;
        public static FleckDef RimPieceClashDirt;
        public static FleckDef RimPieceClashCrack;
        public static SoundDef RimPieceSoundConquerorBlast;
        public static SoundDef RimPieceSoundConquerorClash;
        public static SoundDef RimPieceSoundConquerorStrike;
        public static SoundDef RimPieceSoundRaimeiHakke;
        public static SoundDef RimPieceSoundGalaxyImpact;
        public static SoundDef RimPieceSoundKamusari;
        public static HediffDef RimPieceHakiExhaustion;
        public static StatDef RimPieceMaxHaki;
        public static AbilityDef RimPieceArmamentToggle;
        public static AbilityDef RimPieceObservationToggle;
        public static AbilityDef RimPieceConquerorBlast;
        public static AbilityDef RimPieceInfusionToggle;
        public static AbilityDef RimPieceRaimeiHakke;
        public static AbilityDef RimPieceGalaxyImpact;
        public static AbilityDef RimPieceKamusari;

        static HakiDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(HakiDefOf));
        }
    }
}

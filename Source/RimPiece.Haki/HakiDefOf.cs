using RimWorld;
using Verse;

namespace RimPiece.Haki
{
    [DefOf]
    public static class HakiDefOf
    {
        // Always there on Haki users, to show their Observation Haki
        public static HediffDef RimPieceObservationSenses;
        // Only there while the Focus toggle is on
        public static HediffDef RimPieceObservationHaki;
        // Always there on Haki users, to show their Armament Haki
        public static HediffDef RimPieceArmamentMastery;
        // Only there while the Hardening toggle is on
        public static HediffDef RimPieceArmamentHaki;
        // Always there on Conquerors, to show their Conqueror's Haki
        public static HediffDef RimPieceConquerorWill;
        // Only there while the Infusion toggle is on
        public static HediffDef RimPieceConquerorInfusion;
        public static HediffDef RimPieceOverwhelmed;
        public static HediffDef RimPieceFainted;
        public static FleckDef RimPieceConquerorShockwave;
        public static FleckDef RimPieceConquerorClash;
        public static FleckDef RimPieceConquerorFlash;
        public static FleckDef RimPieceConquerorStrike;
        public static SoundDef RimPieceSoundConquerorBlast;
        public static HediffDef RimPieceHakiExhaustion;
        public static StatDef RimPieceMaxHaki;
        public static AbilityDef RimPieceArmamentToggle;
        public static AbilityDef RimPieceObservationToggle;
        public static AbilityDef RimPieceConquerorBlast;
        public static AbilityDef RimPieceInfusionToggle;

        static HakiDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(HakiDefOf));
        }
    }
}

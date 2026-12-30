using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    /// <summary>A stat of a form. It changes with every fruit level above the one that unlocks the form.</summary>
    public class FormStat
    {
        public StatDef stat;
        public float value = 1f;
        public float perLevel;
    }

    /// <summary>
    /// On the hediff of every Zoan form. A fruit can have any number of forms: each one is a hediff with this,
    /// and an ability that switches it on.
    /// </summary>
    public class ZoanFormExtension : DefModExtension
    {
        // Looks. The ears, the tail and so on are the hediff's own renderNodeProperties.
        public string bodyPath;
        public string headPath;
        public float scale = 1f;
        public bool hidesHair;
        // So that clothes fit the new body
        public BodyTypeDef bodyType;

        // An animal's body: only the body is drawn, and it can't use weapons or work
        public bool beast;

        // The fruit level that unlocks the form, from which its stats grow
        public int fromLevel;
        public List<FormStat> factors = new List<FormStat>();
        public List<FormStat> offsets = new List<FormStat>();

        public float staminaPerSecond = 1f;

        public float healPerSecond;
        public int healFromLevel;

        // Rises from the body all the time
        public FleckDef fleck;

        // Given when the form ends because the stamina ran out
        public HediffDef afterEffect;
    }
}

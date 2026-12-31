using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public class FormStat
    {
        public StatDef stat;
        public float value = 1f;
        public float perLevel;
    }

    public class ZoanFormExtension : DefModExtension
    {
        public string bodyPath;
        public string headPath;
        public float scale = 1f;
        public BodyTypeDef bodyType;

        public bool beast;
        public bool awakened;

        public int fromLevel;
        public List<FormStat> factors = new List<FormStat>();
        public List<FormStat> offsets = new List<FormStat>();

        public float staminaPerSecond = 1f;

        public float healPerSecond;
        public int healFromLevel;

        public HediffDef afterEffect;
    }
}

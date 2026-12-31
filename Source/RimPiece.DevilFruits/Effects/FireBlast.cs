using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FireBlast : IExposable
    {
        private const float ExplosionTicksPerTile = 1.5f;

        public Pawn user;
        public int damage;
        public float armorPenetration;
        public float fireChance;
        public float shake;
        public float tilesPerTick;
        public bool ownEffects;

        public void Explode(IntVec3 origin, Map map, List<IntVec3> cells)
        {
            GenExplosion.DoExplosion(origin, map, 0f, DamageDefOf.Flame, user, damage, armorPenetration,
                ignoredThings: new List<Thing> { user }, chanceToStartFire: fireChance, doVisualEffects: !ownEffects,
                propagationSpeed: tilesPerTick * ExplosionTicksPerTile, doSoundEffects: !ownEffects, screenShakeFactor: shake,
                overrideCells: cells);
        }

        public void ExposeData()
        {
            Scribe_References.Look(ref user, "user");
            Scribe_Values.Look(ref damage, "damage");
            Scribe_Values.Look(ref armorPenetration, "armorPenetration");
            Scribe_Values.Look(ref fireChance, "fireChance");
            Scribe_Values.Look(ref shake, "shake", 1f);
            Scribe_Values.Look(ref tilesPerTick, "tilesPerTick", 1f);
            Scribe_Values.Look(ref ownEffects, "ownEffects");
        }
    }
}

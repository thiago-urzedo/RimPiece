using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Hediffs
{
    /// <summary>The small fireballs of Hotarubi that float around an enemy.</summary>
    public class HediffFireflies : HediffWithComps
    {
        private const int GlowInterval = 8;

        public Pawn user;

        public static HediffFireflies On(Pawn pawn)
        {
            return pawn.health.hediffSet.GetFirstHediffOfDef(FruitDefOf.RimPieceFireflies) as HediffFireflies;
        }

        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            if (pawn.Spawned && pawn.IsHashIntervalTick(GlowInterval, delta)) ThrowFirefly();
        }

        private void ThrowFirefly()
        {
            var angle = Rand.Range(0f, 360f);
            var position = pawn.DrawPos + Vector3Utility.HorizontalVectorFromAngle(angle) * Rand.Range(0.4f, 0.9f);
            if (!position.ShouldSpawnMotesAt(pawn.Map)) return;

            var firefly = FleckMaker.GetDataStatic(position, pawn.Map, FruitDefOf.RimPieceFirefly, Rand.Range(0.25f, 0.4f));
            // Sideways, so that they seem to circle around the pawn
            firefly.velocityAngle = angle + 90f;
            firefly.velocitySpeed = 0.4f;
            pawn.Map.flecks.CreateFleck(firefly);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref user, "user");
        }
    }
}

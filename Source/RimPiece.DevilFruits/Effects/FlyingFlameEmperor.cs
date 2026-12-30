using RimPiece.DevilFruits.Abilities;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FlyingFlameEmperor : FireShot
    {
        private const float ArcHeight = 2.5f;
        private const float SpinPerTick = 1.2f;

        public FireBlast blast;

        protected override int AftermathTicks => 170;
        protected override int ShortestFlight => 25;
        protected override float Shake => 0.3f;
        protected override SoundDef PassSound => FruitDefOf.RimPieceSoundSunPass;
        protected override SoundDef HitSound => FruitDefOf.RimPieceSoundSunHit;

        private float Radius => CompAbilityFlameEmperor.RadiusAt(Level);
        private float Size => Mathf.Lerp(CompAbilityFlameEmperor.HeldSizeAt(Level), Radius * 1.15f, Progress);

        private Vector3 Sun
        {
            get
            {
                var height = CompAbilityFlameEmperor.HeldHeightAt(Level) * (1f - Progress) + Mathf.Sin(Progress * Mathf.PI) * ArcHeight;
                return Front + new Vector3(0f, 0f, height);
            }
        }

        protected override void Fly()
        {
            FireEffects.SunTrail(Sun, Front, Map, Size, Age, Level);
        }

        protected override void Hit()
        {
            var center = Front.ToIntVec3();
            FireEffects.SunLands(Front, Map, Level, Radius);
            blast.Explode(center, Map, CompAbilityFlameEmperor.CellsAround(center, Radius, Map));
        }

        protected override void Linger()
        {
            FireEffects.SunBurns(Front, Map, Level, Radius, TicksSinceImpact);
        }

        protected override void DrawFlight(Vector3 position)
        {
            var sun = Sun;
            sun.y = position.y;
            DrawPicture(def.graphicData.Graphic, Seconds, sun, Age * SpinPerTick, Size * 1.4f, Size * 1.4f);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref blast, "blast");
        }
    }
}

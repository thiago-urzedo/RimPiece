using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FireflyBurst : FireShot
    {
        private const int PopInterval = 3;
        private const int PopTicks = 18;

        protected override int AftermathTicks => 50;
        protected override float Shake => 0.06f;
        protected override SoundDef HitSound => FruitDefOf.RimPieceSoundFireflyPop;

        protected override void Fly()
        {
        }

        protected override void Hit()
        {
            FireEffects.FirefliesStrike(Front, Map, Level);
        }

        protected override void Linger()
        {
            var ticks = TicksSinceImpact;
            if (ticks <= PopTicks && ticks % PopInterval == 0) FireEffects.FireflyPops(Front, Map, ticks * 47f);
            FireEffects.FirefliesSmolder(Front, Map, ticks);
        }

        protected override void DrawFlight(Vector3 position)
        {
        }
    }
}

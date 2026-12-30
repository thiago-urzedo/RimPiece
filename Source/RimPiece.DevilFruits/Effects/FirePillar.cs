using RimPiece.DevilFruits.Abilities;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FirePillar : FireShot
    {
        private const int RiseTicks = 9;
        private const int BurnTicks = 55;
        private const int FadeTicks = 16;

        protected override int AftermathTicks => 110;
        protected override float Shake => 0.18f;
        protected override SoundDef HitSound => FruitDefOf.RimPieceSoundPillar;

        private float Radius => CompAbilityHibashira.RadiusAt(Level);

        protected override void Fly()
        {
        }

        protected override void Hit()
        {
            FireEffects.PillarRises(Front, Map, Level, Radius);
        }

        protected override void Linger()
        {
            FireEffects.PillarBurns(Front, Map, Level, Radius, TicksSinceImpact, BurnTicks);
        }

        protected override void DrawFlight(Vector3 position)
        {
        }

        protected override void DrawAftermath(Vector3 position)
        {
            var ticks = TicksSinceImpact;
            if (ticks >= BurnTicks) return;

            var rise = Mathf.Clamp01((ticks + 1f) / RiseTicks);
            var thickness = Mathf.Clamp01((BurnTicks - ticks) / (float)FadeTicks);
            var height = (Radius * 2.2f + 4f) * (1f - (1f - rise) * (1f - rise));
            var width = (Radius * 2f + 1f) * 1.3f * thickness;
            position.z += height / 2f - Radius * 0.75f;
            DrawPicture(def.graphicData.Graphic, Seconds, position, 0f, width, height);
        }
    }
}

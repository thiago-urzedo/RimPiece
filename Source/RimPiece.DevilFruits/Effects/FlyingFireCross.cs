using System.Collections.Generic;
using RimPiece.DevilFruits.Abilities;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FlyingFireCross : FireShot
    {
        private const float FlightSize = 2.4f;
        private const float TrailHalfWidth = 0.9f;
        private const int GrowTicks = 9;
        private const int BurnTicks = 60;
        private const int ShrinkTicks = 18;

        public List<float> armLengths = new List<float>();

        protected override int AftermathTicks => 130;

        private float HalfWidth => CompAbilityJujika.HalfWidthAt(Level);
        private float CoreRadius => HalfWidth * 0.9f + 0.8f;

        protected override float StreamWidth => 0.8f + HalfWidth * 0.2f;

        protected override void Fly()
        {
            FireEffects.FeedStream(Position.ToVector3Shifted(), Front, Map, StreamWidth);
            FireEffects.Trail(Front, Map, Angle, Age, Level, TrailHalfWidth);
        }

        protected override void Hit()
        {
            PlaySound(FruitDefOf.RimPieceSoundFireBurning, Front);
            FireEffects.Impact(Front, Map, Level, CoreRadius);
            for (var i = 0; i < armLengths.Count; i++) FireEffects.ArmLands(Front, Map, ArmAngle(i), armLengths[i], HalfWidth, Level);
        }

        protected override void Linger()
        {
            FireEffects.Aftershock(Front, Map, Level, CoreRadius, TicksSinceImpact);
            if (TicksSinceImpact > BurnTicks) return;

            for (var i = 0; i < armLengths.Count; i++) FireEffects.ArmBurns(Front, Map, ArmAngle(i), armLengths[i], HalfWidth, Level, TicksSinceImpact);
        }

        protected override void DrawFlight(Vector3 position)
        {
            var size = FlightSize * Mathf.Lerp(0.5f, 1f, Age / 6f);
            DrawPicture(def.graphicData.Graphic, Seconds, position, Angle, size, size);
        }

        protected override void DrawAftermath(Vector3 position)
        {
            var ticks = TicksSinceImpact;
            if (ticks >= BurnTicks) return;

            var grown = Mathf.Clamp01((ticks + 1f) / GrowTicks);
            var length = 1f - (1f - grown) * (1f - grown);
            var thickness = Mathf.Clamp01((BurnTicks - ticks) / (float)ShrinkTicks);
            var jet = FruitDefOf.RimPieceFireJet.graphicData.Graphic;
            for (var i = 0; i < armLengths.Count; i++)
            {
                var angle = ArmAngle(i);
                var width = armLengths[i] * length + HalfWidth;
                var middle = position + FireEffects.Offset(angle, width / 2f - HalfWidth * 0.5f);
                DrawPicture(jet, Seconds, middle, angle - 90f, width, (HalfWidth * 2f + 0.9f) * thickness, frameOffset: i);
            }

            position.y += 0.01f;
            var core = (HalfWidth * 2f + 1.6f) * thickness;
            DrawPicture(def.graphicData.Graphic, Seconds, position, Angle, core, core);
        }

        private float ArmAngle(int arm) => Angle + arm * 90f;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref armLengths, "armLengths", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) armLengths ??= new List<float>();
        }
    }
}

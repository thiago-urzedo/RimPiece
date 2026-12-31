using RimPiece.Core.Effects;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Haki.Effects
{
    public class ConquerorClash : ConquerorLightning
    {
        private const int ArcTicks = 32;
        private const float StrongRadius = 6f;

        private static readonly Color Dust = new Color(0.55f, 0.48f, 0.42f, 0.7f);

        private bool IsStrong => _radius >= StrongRadius;

        protected override int BoltCount => IsStrong ? 7 : 5;
        protected override int GrowTicks => 5;
        protected override int HoldTicks => 26;
        protected override int BoltTicks => 44;
        protected override int LifeTicks => 60;
        protected override int FlickerTicks => 5;

        public static void Spawn(Vector3 center, Map map, float radius)
        {
            Spawn((ConquerorClash)ThingMaker.MakeThing(HakiDefOf.RimPieceClash), center, map, radius);
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return (index + jitter) * 360f / BoltCount + _seed % 360;
        }

        protected override void Animate()
        {
            if (_age == GrowTicks) BreakGround();
            if (_age == 10 && IsStrong) FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.3f, color: Red);
            if (_age < HoldTicks)
            {
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * Rand.Range(0.7f, 1f), color: Red.ToTransparent(0.13f));
            }

            if (_age < BoltTicks && _age % (IsStrong ? 3 : 5) == 0)
            {
                var spot = _center + Offset(Rand.Range(0f, 360f), Rand.Range(0.3f, 0.95f) * _radius);
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Rand.Range(0.8f, 1.6f), rotation: Rand.Range(0f, 360f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);
            DrawArcs();
        }

        protected override void Begin()
        {
            HakiDefOf.RimPieceSoundConquerorClash.PlayOneShot(new TargetInfo(Position, Map));
            if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(IsStrong ? 0.07f : 0.04f);

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center, Map, _radius * 1.1f, rotation: Rand.Range(0f, 90f), color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * 1.1f, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.3f, color: White.ToTransparent(0.7f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, _radius * 0.6f, rotation: Rand.Range(0f, 360f), color: Dust);
        }

        private void BreakGround()
        {
            for (var i = 0; i < BoltCount; i++)
            {
                BoltShape(i, 0, out var angle, out var length, out _);
                var crack = length * 0.55f;
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrack, _center + Offset(angle, crack * 0.6f), Map, crack, rotation: angle);
                FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, _center + Offset(angle, _radius * 0.25f), Map, Rand.Range(1.1f, 1.8f),
                    angle, Rand.Range(1.5f, 3.5f), Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
            }
        }

        private void DrawArcs()
        {
            if (_age >= ArcTicks) return;

            var progress = (_age + 1f) / ArcTicks;
            var size = Mathf.Lerp(0.4f, 2.1f, 1f - (1f - progress) * (1f - progress)) * _radius;
            var graphic = (Graphic_FleckFrames)HakiDefOf.RimPieceClashArc.graphicData.Graphic;
            for (var i = 0; i < 3; i++)
            {
                var angle = _seed % 360 + i * 120f;
                Draw(graphic.MaterialAt(0f, i), _center, angle, size, size, Mathf.Clamp01((1f - progress) * 2.5f));
            }
        }
    }
}

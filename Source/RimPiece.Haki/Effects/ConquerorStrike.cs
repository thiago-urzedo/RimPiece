using RimPiece.Core.Effects;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Haki.Effects
{
    public class ConquerorStrike : ConquerorLightning
    {
        private const float StrongRadius = 2.7f;
        private const float WeakRadius = 1.6f;
        private const float FanAngle = 210f;

        private float _angle;

        private bool IsStrong => _radius >= StrongRadius;

        protected override int BoltCount => IsStrong ? 4 : _radius < WeakRadius ? 2 : 3;
        protected override int GrowTicks => 3;
        protected override int HoldTicks => 10;
        protected override int BoltTicks => 22;
        protected override int LifeTicks => 24;
        protected override int FlickerTicks => 4;

        public static void Spawn(Vector3 center, Map map, float radius, float angle)
        {
            var strike = (ConquerorStrike)ThingMaker.MakeThing(HakiDefOf.RimPieceInfusedStrike);
            strike._angle = angle;
            Spawn(strike, center, map, radius);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _angle, "angle");
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return _angle + ((index + 0.5f + jitter) / BoltCount - 0.5f) * FanAngle;
        }

        protected override void Begin()
        {
            HakiDefOf.RimPieceSoundConquerorStrike.PlayOneShot(new TargetInfo(Position, Map));
            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center, Map, _radius * 0.8f, rotation: Rand.Range(0f, 90f), color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * 0.8f, color: White.ToTransparent(0.7f));
            if (IsStrong) FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, _radius * 0.3f, rotation: Rand.Range(0f, 360f), color: Red.ToTransparent(0.25f));
        }

        protected override void Animate()
        {
            if (_age < HoldTicks) FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * 0.7f, color: Red.ToTransparent(0.13f));
            if (_age % 6 != 0 || _age > HoldTicks * 2) return;

            var spot = _center + Offset(_angle + Rand.Range(-90f, 90f), Rand.Range(0.4f, 1f) * _radius);
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Mathf.Clamp(_radius * 0.35f, 0.4f, 1f), rotation: Rand.Range(0f, 360f));
        }
    }
}

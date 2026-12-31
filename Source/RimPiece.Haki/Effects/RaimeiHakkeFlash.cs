using RimPiece.Core.Effects;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Haki.Effects
{
    public class RaimeiHakkeFlash : ConquerorLightning
    {
        private const float HitRadius = 5f;
        private const float FanAngle = 190f;
        private const float TrailPiece = 4.5f;
        private const float TrailWidth = 1.5f;

        private static readonly Color Dust = new Color(0.55f, 0.48f, 0.42f, 0.7f);

        private Vector3 _from;
        private bool _hit;

        private float Angle => (_center - _from).AngleFlat();
        private float Distance => (_center - _from).MagnitudeHorizontal();

        protected override int BoltCount => _hit ? 6 : 0;
        protected override int GrowTicks => 3;
        protected override int HoldTicks => 26;
        protected override int BoltTicks => 46;
        protected override int LifeTicks => 60;
        protected override int FlickerTicks => 5;

        public static void Spawn(Vector3 from, Vector3 center, Map map, bool hit)
        {
            var flash = (RaimeiHakkeFlash)ThingMaker.MakeThing(HakiDefOf.RimPieceRaimeiHakkeFlash);
            flash._from = from;
            flash._hit = hit;
            Spawn(flash, center, map, HitRadius);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _from, "from");
            Scribe_Values.Look(ref _hit, "hit");
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return Angle + ((index + 0.5f + jitter) / BoltCount - 0.5f) * FanAngle;
        }

        protected override void Begin()
        {
            for (var along = 0.5f; along < Distance; along += 1.2f)
            {
                var spot = _from + Offset(Angle, along);
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, spot, Map, 1.8f, color: Red.ToTransparent(0.5f));
                FleckThrower.Throw(HakiDefOf.RimPieceClashDust, spot, Map, 0.7f, rotation: Rand.Range(0f, 360f), color: Dust.ToTransparent(0.4f));
            }

            if (!_hit) return;

            HakiDefOf.RimPieceSoundRaimeiHakke.PlayOneShot(new TargetInfo(Position, Map));
            if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.1f);

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center, Map, _radius * 1.2f, rotation: Rand.Range(0f, 90f), color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * 1.2f, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.35f, color: White.ToTransparent(0.7f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, _radius * 0.6f, rotation: Rand.Range(0f, 360f), color: Dust);
        }

        protected override void Animate()
        {
            if (!_hit) return;

            if (_age == GrowTicks) BreakGround();
            if (_age == 8) FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.3f, color: Red);
            if (_age < HoldTicks) FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * Rand.Range(0.7f, 1f), color: Red.ToTransparent(0.13f));
            if (_age % 4 != 0 || _age >= BoltTicks) return;

            var spot = _center + Offset(Angle + Rand.Range(-95f, 95f), Rand.Range(0.3f, 0.95f) * _radius);
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Rand.Range(0.8f, 1.5f), rotation: Rand.Range(0f, 360f));
        }

        private void BreakGround()
        {
            for (var i = 0; i < BoltCount; i++)
            {
                BoltShape(i, 0, out var angle, out var length, out _);
                var crack = length * 0.6f;
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrack, _center + Offset(angle, crack * 0.6f), Map, crack, rotation: angle);
                FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, _center + Offset(angle, 1f), Map, Rand.Range(1.1f, 1.8f),
                    angle, Rand.Range(2.5f, 5f), Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            DrawTrail();
            base.DrawAt(drawLoc, flip);
        }

        private void DrawTrail()
        {
            if (_age >= BoltTicks || Distance < 1f) return;

            var graphic = (Graphic_FleckFrames)HakiDefOf.RimPieceClash.graphicData.Graphic;
            var pieces = Mathf.Max(1, Mathf.CeilToInt(Distance / (TrailPiece * 0.6f)));
            var length = Mathf.Min(TrailPiece, Distance);
            for (var i = 0; i < pieces; i++)
            {
                var part = pieces == 1 ? 1f : i / (pieces - 1f);
                var alpha = Mathf.InverseLerp(BoltTicks, HoldTicks * 0.5f, _age + (1f - part) * HoldTicks * 0.8f);
                if (alpha <= 0f) continue;

                Rand.PushState(Gen.HashCombineInt(_seed, i, _age / FlickerTicks, 7));
                var tilt = Rand.Range(-7f, 7f);
                var variant = Rand.Range(0, 4);
                Rand.PopState();

                var middle = Mathf.Lerp(length / 2f, Distance - length / 2f, part);
                Draw(graphic.MaterialAt(0f, variant), _from + Offset(Angle, middle), Angle + tilt, TrailWidth, length, alpha);
            }
        }
    }
}

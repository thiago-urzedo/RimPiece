using RimPiece.Core.Effects;
using RimPiece.Haki.Components;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Effects
{
    public class ConquerorPressure : ConquerorLightning
    {
        private const int WaveTicks = 42;
        private const int WaveDelay = 9;
        private const int DustPuffs = 7;

        private static readonly Color Dust = new Color(0.55f, 0.48f, 0.42f, 0.55f);

        private int _level;

        private int Waves => _level >= CompHaki.InfusionLevel ? 3 : _level >= CompHaki.ControlLevel ? 2 : 1;

        protected override int BoltCount => 5 + Waves;
        protected override int GrowTicks => 9;
        protected override int HoldTicks => 30;
        protected override int BoltTicks => 54;
        protected override int LifeTicks => 75;
        protected override int FlickerTicks => 5;
        protected override float BoltWidthPerLength => 0.2f;

        public static void Spawn(Pawn user, float radius, int level)
        {
            var pressure = (ConquerorPressure)ThingMaker.MakeThing(HakiDefOf.RimPiecePressure);
            pressure._level = level;
            Spawn(pressure, user.DrawPos, user.Map, radius);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _level, "level");
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return (index + jitter) * 360f / BoltCount + _seed % 360;
        }

        protected override void Begin()
        {
            if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.1f);

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center, Map, 7f, rotation: Rand.Range(0f, 90f), color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, 6f, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, 2f, color: White.ToTransparent(0.7f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, 4f, rotation: Rand.Range(0f, 360f), color: Dust);

            for (var i = 0; i < BoltCount; i++)
            {
                BoltShape(i, 0, out var angle, out _, out _);
                var crack = Rand.Range(3f, 5f);
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrack, _center + Offset(angle, crack * 0.55f), Map, crack, rotation: angle);
                FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, _center + Offset(angle, 1.2f), Map, Rand.Range(1.2f, 2f),
                    angle, Rand.Range(3f, 6f), Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
            }
        }

        protected override void Animate()
        {
            if (_age < HoldTicks) FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, Rand.Range(4f, 5.5f), color: Red.ToTransparent(0.13f));
            if (_age < BoltTicks && _age % 2 == 0)
            {
                var spot = _center + Offset(Rand.Range(0f, 360f), Mathf.Sqrt(Rand.Value) * WaveRadius(_age));
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Rand.Range(0.9f, 1.8f), rotation: Rand.Range(0f, 360f));
            }

            if (_age > WaveTicks) return;

            if (_age % 6 == 0)
            {
                for (var i = 0; i < DustPuffs; i++)
                {
                    var angle = (i + Rand.Value) * 360f / DustPuffs;
                    FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, _center + Offset(angle, WaveRadius(_age)), Map, Rand.Range(0.8f, 1.4f),
                        angle, Rand.Range(2f, 4f), Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
                }
            }

            StrikePawns(WaveRadius(_age - 1), WaveRadius(_age));
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);
            DrawWaves(Waves, WaveDelay, WaveTicks);
        }

        private float WaveRadius(int age)
        {
            return WaveRadius(age, WaveTicks);
        }

        private void StrikePawns(float from, float to)
        {
            foreach (var pawn in Map.mapPawns.AllPawnsSpawned)
            {
                var distance = (pawn.DrawPos - _center).MagnitudeHorizontal();
                if (distance <= from || distance > to || distance < 0.5f || !pawn.RaceProps.IsFlesh) continue;

                FleckThrower.Throw(HakiDefOf.RimPieceClashStar, pawn.DrawPos, Map, 1f, rotation: Rand.Range(0f, 90f), color: Red);
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, pawn.DrawPos, Map, 2f, rotation: Rand.Range(0f, 360f));
            }
        }
    }
}

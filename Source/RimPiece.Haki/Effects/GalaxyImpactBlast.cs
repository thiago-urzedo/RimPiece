using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Effects;
using RimPiece.Haki.Components;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Haki.Effects
{
    public class GalaxyImpactBlast : ConquerorLightning
    {
        private const int WaveTicks = 30;
        private const int Waves = 3;
        private const int WaveDelay = 5;
        private const int DustPuffs = 9;

        private static readonly Color Dust = new Color(0.55f, 0.48f, 0.42f, 0.7f);

        private Pawn _user;
        private HashSet<int> _struck = new HashSet<int>();

        protected override int BoltCount => 9;
        protected override int GrowTicks => 6;
        protected override int HoldTicks => 34;
        protected override int BoltTicks => 60;
        protected override int LifeTicks => 80;
        protected override int FlickerTicks => 5;
        protected override float BoltWidthPerLength => 0.26f;

        public static void Spawn(Pawn user, float radius)
        {
            var blast = (GalaxyImpactBlast)ThingMaker.MakeThing(HakiDefOf.RimPieceGalaxyImpactBlast);
            blast._user = user;
            Spawn(blast, user.Position.ToVector3Shifted(), user.Map, radius);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref _user, "user");
            Scribe_Collections.Look(ref _struck, "struck", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) _struck ??= new HashSet<int>();
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return (index + jitter) * 360f / BoltCount + _seed % 360;
        }

        protected override void Begin()
        {
            HakiDefOf.RimPieceSoundGalaxyImpact.PlayOneShot(new TargetInfo(Position, Map));
            if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.3f);

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center, Map, _radius * 1.6f, rotation: Rand.Range(0f, 90f), color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, _radius * 1.6f, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.35f, color: White.ToTransparent(0.8f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, _radius * 0.8f, rotation: Rand.Range(0f, 360f), color: Dust);
        }

        protected override void Animate()
        {
            if (_age == GrowTicks) BreakGround();
            if (_age == 7 || _age == 15) FleckThrower.Throw(HakiDefOf.RimPieceClashRing, _center, Map, _radius * 0.3f, color: Red);

            var wave = WaveRadius(_age, WaveTicks);
            if (_age < HoldTicks)
            {
                var strength = 1f - (float)_age / HoldTicks;
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, wave * 1.5f, color: Red.ToTransparent(0.3f * strength));
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center, Map, wave * 0.8f, color: White.ToTransparent(0.25f * strength));
            }

            if (_age < BoltTicks && _age % 2 == 0)
            {
                var spot = _center + Offset(Rand.Range(0f, 360f), Mathf.Sqrt(Rand.Value) * wave);
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Rand.Range(1f, 2f), rotation: Rand.Range(0f, 360f));
            }

            if (_age > WaveTicks) return;

            if (_age % 4 == 0) RaiseDust(wave);
            StrikeWithin(wave);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            DrawWaves(Waves, WaveDelay, WaveTicks);
            base.DrawAt(drawLoc, flip);
        }

        private void RaiseDust(float wave)
        {
            for (var i = 0; i < DustPuffs; i++)
            {
                var angle = (i + Rand.Value) * 360f / DustPuffs;
                var spot = _center + Offset(angle, wave);
                FleckThrower.Throw(HakiDefOf.RimPieceClashDust, spot, Map, Rand.Range(0.8f, 1.4f), angle, 3f, Rand.Range(0f, 360f), color: Dust.ToTransparent(0.45f));
                FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, spot, Map, Rand.Range(1f, 1.9f), angle, Rand.Range(3f, 6f), Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
            }
        }

        private void BreakGround()
        {
            for (var i = 0; i < BoltCount * 2; i++)
            {
                BoltShape(i, 0, out var angle, out var length, out _);
                var crack = length * (i < BoltCount ? 0.65f : 0.4f);
                if (i >= BoltCount) angle += 180f / BoltCount;
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrack, _center + Offset(angle, crack * 0.55f), Map, crack, rotation: angle);
            }
        }

        private void StrikeWithin(float wave)
        {
            var haki = _user?.GetComp<CompHaki>();
            if (haki == null) return;

            foreach (var pawn in Map.mapPawns.AllPawnsSpawned.ToList())
            {
                if (pawn != _user && pawn.Spawned && !pawn.Dead) Strike(haki, pawn, pawn.Position, wave);
            }

            foreach (var cell in GenRadial.RadialCellsAround(Position, wave, true))
            {
                if (!cell.InBounds(Map)) continue;

                foreach (var thing in cell.GetThingList(Map).ToList())
                {
                    if (thing.def.useHitPoints && !thing.Destroyed && (thing is Building || thing is Plant)) Strike(haki, thing, cell, wave);
                }
            }
        }

        private void Strike(CompHaki haki, Thing target, IntVec3 cell, float wave)
        {
            var distance = cell.DistanceTo(Position);
            if (distance > wave || !_struck.Add(target.thingIDNumber)) return;

            haki.HitWithGalaxyImpact(target, Position, distance, _radius);
        }
    }
}

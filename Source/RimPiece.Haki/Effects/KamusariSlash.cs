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
    public class KamusariSlash : ConquerorLightning
    {
        private const int SwingFrames = 5;
        private const int FullFrames = 3;
        private const int TicksPerFrame = 2;
        private const int SwingTicks = SwingFrames * TicksPerFrame;
        private const int FullTicks = 24;
        private const int GoneTicks = 38;
        private const int WaveTicks = 30;
        private const float FanAngle = 180f;
        private const float PictureReach = 0.44f;

        private static readonly Color Dust = new Color(0.55f, 0.48f, 0.42f, 0.6f);

        private Pawn _user;
        private ThingDef _weapon;
        private float _angle;
        private float _damage;
        private HashSet<int> _struck = new HashSet<int>();
        private HashSet<int> _pressed = new HashSet<int>();

        protected override int BoltCount => 8;
        protected override int GrowTicks => 12;
        protected override int HoldTicks => 32;
        protected override int BoltTicks => 52;
        protected override int LifeTicks => 66;
        protected override int FlickerTicks => 5;
        protected override float BoltWidthPerLength => 0.22f;

        public static void Spawn(Pawn user, float angle, float damage, ThingDef weapon)
        {
            var slash = (KamusariSlash)ThingMaker.MakeThing(HakiDefOf.RimPieceKamusariSlash);
            slash._user = user;
            slash._angle = angle;
            slash._damage = damage;
            slash._weapon = weapon;
            Spawn(slash, user.Position.ToVector3Shifted(), user.Map, CompHaki.KamusariFaintRadius);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref _user, "user");
            Scribe_Defs.Look(ref _weapon, "weapon");
            Scribe_Values.Look(ref _angle, "angle");
            Scribe_Values.Look(ref _damage, "damage");
            Scribe_Collections.Look(ref _struck, "struck", LookMode.Value);
            Scribe_Collections.Look(ref _pressed, "pressed", LookMode.Value);
            if (Scribe.mode != LoadSaveMode.PostLoadInit) return;

            _struck ??= new HashSet<int>();
            _pressed ??= new HashSet<int>();
        }

        protected override float BoltAngle(int index, float jitter)
        {
            return _angle + ((index + 0.5f + jitter) / BoltCount - 0.5f) * FanAngle;
        }

        protected override void Begin()
        {
            HakiDefOf.RimPieceSoundKamusari.PlayOneShot(new TargetInfo(Position, Map));
            if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.25f);

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, _center + Offset(_angle, 1f), Map, 9f, rotation: _angle, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center + Offset(_angle, 1f), Map, 8f, color: White);
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, _center, Map, 5f, rotation: Rand.Range(0f, 360f), color: Dust);
        }

        protected override void Animate()
        {
            if (_age <= SwingTicks) Swing();
            if (_age == SwingTicks) BreakGround();

            if (_age < HoldTicks)
            {
                var strength = 1f - (float)_age / HoldTicks;
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, _center + Offset(_angle, 2f), Map, 9f, color: Red.ToTransparent(0.25f * strength));
            }

            if (_age < BoltTicks && _age % 2 == 0)
            {
                var spot = _center + Offset(_angle + Rand.Range(-90f, 90f), Rand.Range(0.2f, 0.9f) * _radius);
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, Rand.Range(0.9f, 1.8f), rotation: Rand.Range(0f, 360f));
            }

            if (_age <= WaveTicks) Press();
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            DrawWaves(1, 0, WaveTicks);
            base.DrawAt(drawLoc, flip);
            if (_age >= GoneTicks) return;

            var graphic = (Graphic_FleckFrames)HakiDefOf.RimPieceClashCrescent.graphicData.Graphic;
            var frame = _age < SwingTicks ? _age / TicksPerFrame : SwingFrames + _age / 4 % FullFrames;
            var fade = Mathf.InverseLerp(GoneTicks, FullTicks, _age);
            var size = CompHaki.KamusariReach / PictureReach * (1f + 0.12f * Mathf.InverseLerp(SwingTicks, GoneTicks, _age));
            Draw(graphic.MaterialAt(0f, frame), _center, _angle, size, size, fade);
        }

        private void Swing()
        {
            var haki = _user?.GetComp<CompHaki>();
            if (haki == null) return;

            var turned = Mathf.Lerp(-CompHaki.KamusariHalfAngle, CompHaki.KamusariHalfAngle, (float)_age / SwingTicks);
            var blade = _center + Offset(_angle + turned, CompHaki.KamusariReach * 0.85f);
            FleckThrower.Throw(HakiDefOf.RimPieceClashDirt, blade, Map, Rand.Range(1.2f, 2f), _angle + turned, Rand.Range(3f, 6f),
                Rand.Range(0f, 360f), Rand.Range(-60f, 60f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashDust, blade, Map, 1.2f, _angle + turned, 2.5f, Rand.Range(0f, 360f), color: Dust.ToTransparent(0.45f));

            foreach (var cell in CompHaki.KamusariArc(Position, _angle, Map).Where(cell => CompHaki.TurnTo(Position, cell, _angle) <= turned).ToList())
            {
                foreach (var thing in cell.GetThingList(Map).ToList())
                {
                    if (thing == _user || thing.Destroyed || !(thing is Pawn) && !(thing is Building) || _struck.Contains(thing.thingIDNumber)) continue;
                    if (!GenSight.LineOfSight(Position, cell, Map, skipFirstCell: true)) continue;

                    _struck.Add(thing.thingIDNumber);
                    if (thing is Pawn victim) Cut(haki, victim);
                    else if (thing.def.useHitPoints) haki.CutWithKamusari((Building)thing, _damage, cell - Position);
                }
            }
        }

        private void Cut(CompHaki haki, Pawn victim)
        {
            var spot = victim.DrawPos;
            if (!haki.CutWithKamusari(victim, _damage, victim.Position - Position, _weapon)) return;

            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, spot, Map, 3f, rotation: Rand.Range(0f, 90f), color: Red);
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, Map, 2f, rotation: Rand.Range(0f, 360f));
        }

        private void Press()
        {
            var haki = _user?.GetComp<CompHaki>();
            if (haki == null) return;

            var wave = WaveRadius(_age, WaveTicks);
            foreach (var pawn in Map.mapPawns.AllPawnsSpawned.ToList())
            {
                if (pawn == _user || pawn.Dead || !pawn.Spawned || !pawn.Position.InHorDistOf(Position, wave) || !_pressed.Add(pawn.thingIDNumber)) continue;

                haki.PressWithKamusari(pawn);
            }
        }

        private void BreakGround()
        {
            for (var i = 0; i < BoltCount; i++)
            {
                BoltShape(i, 0, out var angle, out var length, out _);
                var crack = length * 0.6f;
                FleckThrower.Throw(HakiDefOf.RimPieceClashCrack, _center + Offset(angle, crack * 0.6f), Map, crack, rotation: angle);
            }
        }
    }
}

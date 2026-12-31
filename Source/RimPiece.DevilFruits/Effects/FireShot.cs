using RimPiece.Core.Effects;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.DevilFruits.Effects
{
    public abstract class FireShot : Thing
    {
        protected const float AboveFlames = 0.1f;

        private const int StreamFadeTicks = 14;
        private const float HandDistance = 0.45f;
        private const float TailHeightPerWidth = 1.5f;
        private const float TailLengthPerHeight = 1.7f;
        private const float TailOverlap = 0.3f;

        private readonly FireStream _stream = new FireStream();
        private Pawn _user;
        private float _angle;
        private float _distance;
        private float _speed;
        private int _level;
        private int _age;

        protected float Angle => _angle;
        protected int Level => _level;
        protected int Age => _age;
        protected float Seconds => _age / 60f;
        protected int TicksSinceImpact => _age - FlightTicks;
        protected Vector3 Front => Position.ToVector3Shifted() + FireEffects.Offset(_angle, _distance * Progress);
        protected float Progress => Mathf.Clamp01(_age / (float)FlightTicks);

        protected abstract int AftermathTicks { get; }
        protected virtual int ShortestFlight => 1;
        protected virtual float Shake => 0.12f;
        protected virtual float StreamWidth => 0f;
        protected virtual SoundDef PassSound => FruitDefOf.RimPieceSoundFirePass;
        protected virtual SoundDef HitSound => FruitDefOf.RimPieceSoundFireHit;

        private int FlightTicks => Mathf.Max(ShortestFlight, Mathf.CeilToInt(_distance / _speed));

        public static T Make<T>(ThingDef def, float angle, float distance, float speed, int level) where T : FireShot
        {
            var shot = (T)ThingMaker.MakeThing(def);
            shot._angle = angle;
            shot._distance = distance;
            shot._speed = speed;
            shot._level = level;
            return shot;
        }

        public void Launch(IntVec3 from, Map map, Pawn user = null)
        {
            _user = user;
            GenSpawn.Spawn(this, from, map);
            FireEffects.Launch(from.ToVector3Shifted() + FireEffects.Offset(_angle, 0.5f), map, _angle);
            PlaySound(PassSound, from.ToVector3Shifted() + FireEffects.Offset(_angle, _distance / 2f));
        }

        protected abstract void Fly();
        protected abstract void Hit();
        protected abstract void Linger();
        protected abstract void DrawFlight(Vector3 position);

        protected virtual void DrawAftermath(Vector3 position)
        {
        }

        protected override void Tick()
        {
            _age++;
            if (_age == 1) HoldPose();
            if (_age < FlightTicks)
            {
                Fly();
            }
            else if (_age == FlightTicks)
            {
                PlaySound(HitSound, Front);
                Hit();
                if (Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(Shake);
            }
            else if (TicksSinceImpact < AftermathTicks)
            {
                Linger();
            }
            else
            {
                Destroy();
            }
        }

        protected void PlaySound(SoundDef sound, Vector3 position)
        {
            sound.PlayOneShot(new TargetInfo(position.ToIntVec3(), Map));
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            var position = Front;
            position.y = def.Altitude + AboveFlames;
            if (StreamWidth > 0f) DrawStream();
            if (_age < FlightTicks) DrawFlight(position);
            else DrawAftermath(position);
        }

        private void HoldPose()
        {
            if (_user == null || !_user.Spawned || _user.Downed || _user.stances.FullBodyBusy && !(_user.stances.curStance is Stance_Cooldown)) return;

            _user.stances.SetStance(new Stance_Cooldown(FlightTicks, Front.ToIntVec3() + (FireEffects.Offset(_angle, _distance)).ToIntVec3(), null));
        }

        private void DrawStream()
        {
            var burnedOut = Mathf.Clamp01(TicksSinceImpact / (float)StreamFadeTicks);
            if (burnedOut >= 1f) return;

            var hand = Position.ToVector3Shifted() + FireEffects.Offset(_angle, HandDistance);
            var tip = Vector3.Lerp(hand, Front, burnedOut);
            var left = (Front - tip).MagnitudeHorizontal();
            var tailHeight = FireStream.TailWidthOf(StreamWidth) * TailHeightPerWidth;
            var tailLength = Mathf.Min(tailHeight * TailLengthPerHeight, left);
            var altitude = def.Altitude + AboveFlames / 2f;
            _stream.Draw(tip + FireEffects.Offset(_angle, tailLength * TailOverlap), Front, altitude, StreamWidth, tailLength, Seconds);

            var tail = tip + FireEffects.Offset(_angle, tailLength / 2f);
            tail.y = altitude + 0.01f;
            DrawPicture(FruitDefOf.RimPieceFireTail.graphicData.Graphic, Seconds, tail, _angle + 90f, tailLength, tailHeight);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            _stream.Clear();
            base.DeSpawn(mode);
        }

        protected static void DrawPicture(Graphic graphic, float seconds, Vector3 position, float rotation, float width, float height,
            bool mirrored = false, int frameOffset = 0)
        {
            var matrix = Matrix4x4.TRS(position, Quaternion.AngleAxis(rotation, Vector3.up), new Vector3(width, 1f, height));
            var material = ((Graphic_FleckFrames)graphic).MaterialAt(seconds, frameOffset);
            Graphics.DrawMesh(mirrored ? MeshPool.plane10Flip : MeshPool.plane10, matrix, material, 0);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref _user, "user");
            Scribe_Values.Look(ref _angle, "angle");
            Scribe_Values.Look(ref _distance, "distance");
            Scribe_Values.Look(ref _speed, "speed", 1f);
            Scribe_Values.Look(ref _level, "level");
            Scribe_Values.Look(ref _age, "age");
        }
    }
}

using RimPiece.Core.Effects;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Effects
{
    public abstract class ConquerorLightning : Thing
    {
        private const float AboveItems = 0.1f;
        private const float WavePictureScale = 2.78f;

        protected static readonly Color White = new Color(1f, 0.95f, 0.93f);
        protected static readonly Color Red = new Color(1f, 0.12f, 0.1f);

        protected Vector3 _center;
        protected float _radius = 3f;
        protected int _seed;
        protected int _age;

        protected abstract int BoltCount { get; }
        protected abstract int GrowTicks { get; }
        protected abstract int HoldTicks { get; }
        protected abstract int BoltTicks { get; }
        protected abstract int LifeTicks { get; }
        protected abstract int FlickerTicks { get; }
        protected virtual float BoltWidthPerLength => 0.3f;

        protected abstract float BoltAngle(int index, float jitter);
        protected abstract void Begin();
        protected abstract void Animate();

        protected static void Spawn(ConquerorLightning lightning, Vector3 center, Map map, float radius)
        {
            var cell = center.ToIntVec3();
            if (map == null || !cell.InBounds(map)) return;

            lightning._center = center;
            lightning._radius = radius;
            lightning._seed = Rand.Int;
            GenSpawn.Spawn(lightning, cell, map);
            lightning.Begin();
        }

        protected override void Tick()
        {
            _age++;
            if (_age >= LifeTicks) Destroy();
            else Animate();
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (_age >= BoltTicks) return;

            var grown = Mathf.Clamp01((_age + 1f) / GrowTicks);
            var fading = Mathf.InverseLerp(HoldTicks, BoltTicks, _age);
            var graphic = (Graphic_FleckFrames)HakiDefOf.RimPieceClash.graphicData.Graphic;
            for (var i = 0; i < BoltCount; i++)
            {
                BoltShape(i, _age / FlickerTicks, out var angle, out var length, out var variant);
                length *= grown * (1f - fading * 0.4f);
                var start = Mathf.Min(0.3f, _radius * 0.1f) + fading * _radius * 0.5f;
                Draw(graphic.MaterialAt(0f, variant), _center + Offset(angle, start + length / 2f), angle, length * BoltWidthPerLength, length, 1f - fading);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _center, "center");
            Scribe_Values.Look(ref _radius, "radius", 3f);
            Scribe_Values.Look(ref _seed, "seed");
            Scribe_Values.Look(ref _age, "age");
        }

        protected void BoltShape(int index, int flicker, out float angle, out float length, out int variant)
        {
            Rand.PushState(Gen.HashCombineInt(_seed, index));
            angle = BoltAngle(index, Rand.Range(-0.28f, 0.28f));
            length = Rand.Range(0.6f, 1f) * _radius;
            variant = Rand.Range(0, 4) + flicker;
            Rand.PopState();
        }

        protected float WaveRadius(int age, int waveTicks)
        {
            var left = 1f - Mathf.Clamp01((age + 1f) / waveTicks);
            return Mathf.Lerp(0.6f, _radius, 1f - left * left);
        }

        protected void DrawWaves(int waves, int delay, int waveTicks)
        {
            var graphic = (Graphic_FleckFrames)HakiDefOf.RimPieceClashWave.graphicData.Graphic;
            for (var i = 0; i < waves; i++)
            {
                var age = _age - i * delay;
                if (age < 0 || age >= waveTicks) continue;

                var fade = Mathf.Clamp01((1f - (float)age / waveTicks) * 2.5f) * (1f - i * 0.25f);
                var size = WaveRadius(age, waveTicks) * WavePictureScale;
                Draw(graphic.MaterialAt(0f, i), _center, _seed % 360 + i * 130f, size, size, fade);
            }
        }

        protected static void Draw(Material material, Vector3 position, float angle, float width, float length, float alpha)
        {
            position.y = AltitudeLayer.ItemImportant.AltitudeFor() + AboveItems;
            var matrix = Matrix4x4.TRS(position, Quaternion.AngleAxis(angle, Vector3.up), new Vector3(width, 1f, length));
            Graphics.DrawMesh(MeshPool.plane10, matrix, FadedMaterialPool.FadedVersionOf(material, alpha), 0);
        }

        protected static Vector3 Offset(float angle, float distance)
        {
            return Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward * distance;
        }
    }
}

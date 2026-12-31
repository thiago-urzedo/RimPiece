using RimPiece.Core.Effects;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public static class FireEffects
    {
        private const int ExtraLayersLevel = 10;
        private const int StrongestLevel = 20;

        private static readonly Color White = new Color(1f, 0.97f, 0.85f);
        private static readonly Color Yellow = new Color(1f, 0.82f, 0.35f);
        private static readonly Color Orange = new Color(1f, 0.48f, 0.12f);
        private static readonly Color Firefly = new Color(0.8f, 1f, 0.35f);
        private static readonly Color Dust = new Color(0.5f, 0.42f, 0.36f, 0.8f);
        private static readonly Color Red = new Color(0.95f, 0.2f, 0.08f);

        public static void Gather(Vector3 fist, Map map, float progress, int level)
        {
            var from = Rand.Range(0f, 360f);
            var distance = Rand.Range(0.7f, 1.3f);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGather, fist + Offset(from, distance), map, Rand.Range(0.35f, 0.6f),
                from + 180f, distance * 3f, from + 180f);

            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, fist, map, 1f + progress * 2.2f, color: Orange);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, fist, map, 0.3f + progress * 0.7f, color: Yellow);

            if (Rand.Chance(0.3f + progress * 0.7f))
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireLick, fist + Offset(Rand.Range(0f, 360f), 0.12f), map,
                    0.45f + progress * 0.45f, Rand.Range(-15f, 15f), 0.9f, Rand.Range(-15f, 15f));
            }

            if (level >= ExtraLayersLevel) ThrowEmber(fist + Offset(Rand.Range(0f, 360f), 0.9f), map, 0.5f, 1.4f);
        }

        public static void GatherCross(Vector3 hands, Map map, float angle, float progress)
        {
            if (Find.TickManager.TicksGame % 4 != 0) return;

            FleckThrower.Throw(FruitDefOf.RimPieceFireCrossShort, hands, map, 0.4f + progress * 1.3f, rotation: angle);
        }

        public static void Launch(Vector3 fist, Map map, float angle)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, fist, map, 3.2f, color: White);
            FleckThrower.Throw(FruitDefOf.RimPieceFireRing, fist, map, 0.6f, color: Yellow);
            for (var i = 0; i < 8; i++) ThrowSpark(fist, map, angle + Rand.Range(-40f, 40f), Rand.Range(5f, 10f));
        }

        public static void Trail(Vector3 center, Map map, float angle, int tick, int level, float halfWidth)
        {
            var size = halfWidth / 1.5f;
            for (var i = 0; i < Mathf.RoundToInt(2f * size); i++)
            {
                var back = angle + 180f + Rand.Range(-22f, 22f);
                var aside = Offset(angle + 90f, Rand.Range(-0.5f, 0.5f) * halfWidth);
                FleckThrower.Throw(FruitDefOf.RimPieceFireLick, center + aside - Offset(angle, Rand.Range(1.1f, 1.9f) * size), map,
                    Rand.Range(0.9f, 1.6f) * size, back, Rand.Range(0.6f, 1.8f), back);
            }

            FleckThrower.Throw(FruitDefOf.RimPieceFireGlow, center, map, 4.5f * size, color: Orange.ToTransparent(0.13f));
            ThrowEmber(center + Offset(Rand.Range(0f, 360f), 0.8f), map, 0.8f, 2.4f);
            if (tick % 4 == 0) ThrowSmoke(center - Offset(angle, 1.2f * size), map, Rand.Range(0.8f, 1.4f) * size);
            if (tick % 3 == 0)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, center, map, Rand.Range(1.3f, 1.9f) * size, rotation: Rand.Range(0f, 360f),
                    color: new Color(1f, 1f, 1f, 0.5f));
            }

            if (level >= ExtraLayersLevel && tick % 6 == 0)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, 0.5f, color: Orange);
            }

            if (level >= StrongestLevel) ThrowSpark(center, map, angle + 180f + Rand.Range(-60f, 60f), Rand.Range(4f, 8f));
        }

        public static void Impact(Vector3 center, Map map, int level, float radius)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, center, map, radius * 2.7f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireCracks, center, map, radius * 2.5f, rotation: Rand.Range(0f, 360f), color: Orange);
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, center, map, radius * 2.8f, color: White);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowLong, center, map, radius * 4f, color: Orange.ToTransparent(0.7f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireBurst, center, map, radius * 2.45f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Yellow);

            var extra = level >= StrongestLevel ? 2 : level >= ExtraLayersLevel ? 1 : 0;
            for (var i = 0; i < 16 + extra * 8; i++) ThrowSpark(center, map, Rand.Range(0f, 360f), Rand.Range(3f, 7f) * radius);
            for (var i = 0; i < 14 + extra * 8; i++) ThrowEmber(center + Offset(Rand.Range(0f, 360f), Rand.Range(0f, 0.8f) * radius), map, 0.6f, 3f);
            var puffs = Mathf.RoundToInt(radius * 3.5f);
            for (var i = 0; i < puffs; i++)
            {
                ThrowSmoke(center + Offset(i * 360f / puffs + Rand.Range(-15f, 15f), Rand.Range(0.3f, 0.75f) * radius), map, Rand.Range(1.4f, 2.2f));
            }
        }

        public static void Aftershock(Vector3 center, Map map, int level, float radius, int tick)
        {
            if (level >= ExtraLayersLevel && tick == 7)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Orange);
            }

            if (level >= StrongestLevel && tick == 14)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Red);
                FleckThrower.Throw(FruitDefOf.RimPieceFireBurst, center, map, radius * 1.4f, rotation: Rand.Range(0f, 360f));
            }

            if (tick % 5 == 0) ThrowEmber(center + Offset(Rand.Range(0f, 360f), Rand.Range(0f, 0.75f) * radius), map, 0.3f, 0.9f);
            if (tick % 14 == 0) ThrowSmoke(center + Offset(Rand.Range(0f, 360f), Rand.Range(0f, 0.5f) * radius), map, Rand.Range(0.8f, 1.3f));
        }

        public static void ArmLands(Vector3 center, Map map, float angle, float length, float halfWidth, int level)
        {
            for (var along = 1f; along <= length; along += 0.9f)
            {
                var spot = center + Offset(angle, along);
                FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, spot, map, halfWidth * 2f + 0.9f, rotation: Rand.Range(0f, 360f),
                    color: new Color(1f, 1f, 1f, 0.8f));
                FleckThrower.Throw(FruitDefOf.RimPieceFireCracks, spot, map, halfWidth * 2f + 0.4f, rotation: Rand.Range(0f, 360f), color: Orange);
                FleckThrower.Throw(FruitDefOf.RimPieceFireGlowLong, spot, map, halfWidth * 2f + 2f, color: Orange.ToTransparent(0.25f));
            }

            var tip = center + Offset(angle, length - 0.5f);
            for (var i = 0; i < 6; i++) ThrowSpark(tip, map, angle + Rand.Range(-35f, 35f), Rand.Range(5f, 11f));
            if (level >= StrongestLevel) FleckThrower.Throw(FruitDefOf.RimPieceFireBurst, tip, map, halfWidth * 2.2f, rotation: Rand.Range(0f, 360f));
        }

        public static void ArmBurns(Vector3 center, Map map, float angle, float length, float halfWidth, int level, int tick)
        {
            var spot = center + Offset(angle, Rand.Range(0.8f, length)) + Offset(angle + 90f, Rand.Range(-0.7f, 0.7f) * halfWidth);
            if (tick % 3 == 0)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireLick, spot, map, Rand.Range(0.7f, 1.2f), Rand.Range(-12f, 12f), Rand.Range(0.5f, 1.2f),
                    Rand.Range(-12f, 12f));
            }

            if (tick % 5 == 0 || level >= ExtraLayersLevel && tick % 2 == 0) ThrowEmber(spot, map, 0.6f, 2f);
            if (tick % 16 == 0) ThrowSmoke(spot, map, Rand.Range(0.9f, 1.5f));
        }

        public static void GatherSun(Vector3 user, Map map, float height, float size, float progress, int level)
        {
            var center = user + new Vector3(0f, 0f, height);
            var grown = size * Mathf.Lerp(0.12f, 1f, progress);
            FleckThrower.Throw(FruitDefOf.RimPieceFireSunShort, center, map, grown * 1.4f, rotation: Find.TickManager.TicksGame * 1.2f % 360f);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, center, map, grown * 2f, color: Orange.ToTransparent(0.4f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, user, map, grown * 1.6f, color: Orange.ToTransparent(0.35f));

            var from = Rand.Range(0f, 360f);
            var distance = grown * 0.5f + Rand.Range(1.2f, 2.4f);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGather, center + Offset(from, distance), map, Rand.Range(0.5f, 1f),
                from + 180f, distance * 2.5f, from + 180f);
            if (level >= ExtraLayersLevel || Rand.Chance(0.4f)) ThrowEmber(user + Offset(Rand.Range(0f, 360f), Rand.Range(0.5f, 2.5f)), map, 1f, 2.5f);
        }

        public static void SunTrail(Vector3 sun, Vector3 ground, Map map, float size, int tick, int level)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, ground, map, size * 2f, color: Orange.ToTransparent(0.35f));
            for (var i = 0; i < 3; i++)
            {
                var angle = Rand.Range(0f, 360f);
                FleckThrower.Throw(FruitDefOf.RimPieceFireLick, sun + Offset(angle, size * 0.5f), map, Rand.Range(0.9f, 1.7f), angle,
                    Rand.Range(0.5f, 1.5f), angle);
            }

            ThrowEmber(sun + Offset(Rand.Range(0f, 360f), size * 0.5f), map, 0.8f, 2.4f);
            if (tick % 3 == 0) ThrowSmoke(sun + Offset(Rand.Range(0f, 360f), size * 0.4f), map, Rand.Range(1.4f, 2.4f));
            if (level >= StrongestLevel) ThrowSpark(sun, map, Rand.Range(0f, 360f), Rand.Range(6f, 12f));
        }

        public static void SunLands(Vector3 center, Map map, int level, float radius)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, center, map, radius * 2.6f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireCracks, center, map, radius * 2.4f, rotation: Rand.Range(0f, 360f), color: Orange);
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, center, map, radius * 3f, color: White);
            FleckThrower.Throw(FruitDefOf.RimPieceFireStar, center, map, radius * 3.2f, color: White);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowLong, center, map, radius * 4f, color: Orange.ToTransparent(0.7f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireBlast, center, map, radius * 2.1f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireSmokeRing, center, map, radius * 1.4f, rotation: Rand.Range(0f, 360f), color: Dust);
            FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.7f, color: Yellow);

            var extra = level >= StrongestLevel ? 2 : level >= ExtraLayersLevel ? 1 : 0;
            for (var i = 0; i < 40 + extra * 15; i++) ThrowSpark(center, map, Rand.Range(0f, 360f), Rand.Range(2f, 6f) * radius);
            for (var i = 0; i < 40 + extra * 20; i++) ThrowEmber(RandomSpot(center, radius), map, 0.8f, 4f);
            for (var i = 0; i < radius * 4f; i++) ThrowSmoke(center + Offset(Rand.Range(0f, 360f), Rand.Range(0.5f, 0.95f) * radius), map, Rand.Range(2f, 3.4f));
        }

        public static void SunBurns(Vector3 center, Map map, int level, float radius, int tick)
        {
            if (tick == 8) FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Orange);
            if (level >= ExtraLayersLevel && tick == 16) FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Red);
            if (level >= StrongestLevel && tick >= 10 && tick <= 34 && tick % 4 == 2)
            {
                FleckThrower.Throw(FruitDefOf.RimPieceFireBurst, center + Offset(tick * 47f, radius * 0.6f), map, radius * 0.6f, rotation: Rand.Range(0f, 360f));
            }

            if (tick < 100)
            {
                for (var i = 0; i < 2; i++)
                {
                    FleckThrower.Throw(FruitDefOf.RimPieceFireLick, RandomSpot(center, radius * 0.9f), map, Rand.Range(1f, 1.8f) * (1f - tick / 140f),
                        Rand.Range(-12f, 12f), Rand.Range(0.5f, 1.2f), Rand.Range(-12f, 12f));
                }
            }

            if (tick % 2 == 0) ThrowEmber(RandomSpot(center, radius), map, 0.5f, 1.6f);
            if (tick % 6 == 0) ThrowSmoke(RandomSpot(center, radius * 0.8f), map, Rand.Range(1.2f, 2.2f));
        }

        public static void FeedStream(Vector3 user, Vector3 front, Map map, float width)
        {
            var path = front - user;
            var angle = path.AngleFlat();
            var hand = user + Offset(angle, 0.45f);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, hand, map, 1.2f + width, color: Yellow.ToTransparent(0.6f));

            var side = Rand.Bool ? 1f : -1f;
            var spot = user + path * Rand.Range(0.1f, 0.85f) + Offset(angle + 90f, side * width * 0.35f);
            var drift = angle + side * 25f;
            FleckThrower.Throw(FruitDefOf.RimPieceFireLick, spot, map, Rand.Range(0.4f, 0.7f) * Mathf.Sqrt(width), drift, Rand.Range(1.5f, 3f), drift);
            ThrowEmber(spot, map, 0.6f, 2f);
        }

        public static void PillarRises(Vector3 center, Map map, int level, float radius)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, center, map, radius * 2.8f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireCracks, center, map, radius * 2.5f, rotation: Rand.Range(0f, 360f), color: Orange);
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, center, map, radius * 3f, color: White);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowLong, center, map, radius * 4.5f, color: Orange.ToTransparent(0.7f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Yellow);
            FleckThrower.Throw(FruitDefOf.RimPieceFireSmokeRing, center, map, radius * 1.2f, rotation: Rand.Range(0f, 360f), color: Dust);

            var extra = level >= StrongestLevel ? 2 : level >= ExtraLayersLevel ? 1 : 0;
            for (var i = 0; i < 14 + extra * 6; i++) ThrowSpark(center, map, Rand.Range(-30f, 30f), Rand.Range(6f, 14f));
            for (var i = 0; i < 12; i++)
            {
                var angle = i * 30f;
                FleckThrower.Throw(FruitDefOf.RimPieceFireLick, center + Offset(angle, radius * 0.7f), map, Rand.Range(1f, 1.5f), angle,
                    Rand.Range(1f, 2f), angle);
            }
        }

        public static void PillarBurns(Vector3 center, Map map, int level, float radius, int tick, int burnTicks)
        {
            if (level >= ExtraLayersLevel && tick == 8) FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, radius * 0.6f, color: Orange);
            if (tick % 6 == 0) ThrowSmoke(RandomSpot(center, radius), map, Rand.Range(1f, 1.7f));
            if (tick >= burnTicks)
            {
                if (tick % 4 == 0) ThrowEmber(RandomSpot(center, radius), map, 0.4f, 1.2f);
                return;
            }

            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowShort, center, map, radius * 3f, color: Orange.ToTransparent(0.35f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireLick, RandomSpot(center, radius), map, Rand.Range(0.8f, 1.3f), Rand.Range(-10f, 10f),
                Rand.Range(2f, 4f), Rand.Range(-10f, 10f));
            ThrowEmber(center + new Vector3(Rand.Range(-0.7f, 0.7f) * radius, 0f, Rand.Range(0f, 5f)), map, 2f, 5f);
        }

        public static void FirefliesStrike(Vector3 center, Map map, int level)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, center, map, 2.6f, color: Firefly);
            FleckThrower.Throw(FruitDefOf.RimPieceFirePop, center, map, 3.4f, rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireRing, center, map, 0.5f, color: Firefly);
            FleckThrower.Throw(FruitDefOf.RimPieceFireGlowLong, center, map, 4f, color: Orange.ToTransparent(0.5f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireScorch, center, map, 2f, rotation: Rand.Range(0f, 360f));
            for (var i = 0; i < (level >= StrongestLevel ? 22 : 14); i++)
            {
                var angle = Rand.Range(0f, 360f);
                FleckThrower.Throw(FruitDefOf.RimPieceFireSpark, center, map, Rand.Range(0.4f, 0.8f), angle, Rand.Range(4f, 10f), angle,
                    color: Rand.Bool ? Firefly : Yellow);
            }
        }

        public static void FireflyPops(Vector3 center, Map map, float angle)
        {
            var spot = center + Offset(angle, Rand.Range(0.6f, 1f));
            FleckThrower.Throw(FruitDefOf.RimPieceFirePop, spot, map, Rand.Range(1.3f, 1.9f), rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(FruitDefOf.RimPieceFireFlash, spot, map, 0.9f, color: Firefly);
        }

        public static void FirefliesSmolder(Vector3 center, Map map, int tick)
        {
            if (tick % 3 == 0) ThrowEmber(RandomSpot(center, 0.8f), map, 0.5f, 1.8f);
            if (tick % 9 == 0) ThrowSmoke(RandomSpot(center, 0.6f), map, Rand.Range(0.7f, 1.2f));
        }

        public static Vector3 Offset(float angle, float distance)
        {
            return Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward * distance;
        }

        private static Vector3 RandomSpot(Vector3 center, float radius)
        {
            return center + Offset(Rand.Range(0f, 360f), Mathf.Sqrt(Rand.Value) * radius);
        }

        private static void ThrowSpark(Vector3 position, Map map, float angle, float speed)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireSpark, position, map, Rand.Range(0.4f, 0.8f), angle, speed, angle,
                color: Rand.Bool ? Yellow : White);
        }

        private static void ThrowEmber(Vector3 position, Map map, float minSpeed, float maxSpeed)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireEmber, position, map, Rand.Range(0.08f, 0.18f), Rand.Range(-70f, 70f),
                Rand.Range(minSpeed, maxSpeed), color: Rand.Bool ? Orange : Yellow);
        }

        private static void ThrowSmoke(Vector3 position, Map map, float size)
        {
            FleckThrower.Throw(FruitDefOf.RimPieceFireSmoke, position, map, size, Rand.Range(-25f, 25f), Rand.Range(0.3f, 0.7f),
                Rand.Range(-20f, 20f), Rand.Range(-15f, 15f));
        }
    }
}

using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    public static class FutureSightLogic
    {
        // One impact can pass through several patched methods, when a projectile's Impact calls its parent's.
        // These remember the last roll so that each impact gets only one.
        private static Projectile _lastProjectile;
        private static Thing _lastTarget;
        private static int _lastTick;

        public static bool Prefix(Projectile __instance, Thing hitThing)
        {
            if (__instance == null || __instance.Destroyed) return true;
            if (!(hitThing is Pawn pawn) || pawn.Dead) return true;

            // Blasts are handled when they damage the pawn, see PatchBlastEvasion
            if (__instance.def.projectile.explosionRadius > 0f) return true;

            var haki = pawn.GetComp<CompHaki>();
            if (haki == null) return true;

            var damageDef = __instance.DamageDef;
            if (damageDef == null || !damageDef.harmsHealth || damageDef.consideredHelpful) return true;

            var tick = Find.TickManager.TicksGame;
            if (_lastProjectile == __instance && _lastTarget == pawn && _lastTick == tick) return true;
            _lastProjectile = __instance;
            _lastTarget = pawn;
            _lastTick = tick;

            if (!haki.TryEvade(haki.GetEvasionChance(), __instance.DamageAmount, __instance.Launcher)) return true;

            __instance.Destroy();
            return false;
        }
    }
}

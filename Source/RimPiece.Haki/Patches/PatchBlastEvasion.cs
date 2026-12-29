using System.Collections.Generic;
using HarmonyLib;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    /// <summary>Lets Future Sight evade explosions. Everyone else in the blast is still hit.</summary>
    [HarmonyPatch(typeof(DamageWorker), "ExplosionDamageThing")]
    public static class PatchBlastEvasion
    {
        public static bool Prefix(Explosion explosion, Thing t, List<Thing> damagedThings, List<Thing> ignoredThings, IntVec3 cell)
        {
            if (!(t is Pawn pawn) || pawn.Dead || !explosion.damType.harmsHealth) return true;
            if (damagedThings.Contains(t) || (ignoredThings != null && ignoredThings.Contains(t))) return true;

            var haki = pawn.GetComp<CompHaki>();
            if (haki == null) return true;

            if (!haki.TryEvade(haki.GetBlastEvasionChance(), explosion.GetDamageAmountAt(cell), explosion.instigator)) return true;

            // Counts as done, so the rest of this explosion doesn't roll again
            damagedThings.Add(t);
            return false;
        }
    }
}

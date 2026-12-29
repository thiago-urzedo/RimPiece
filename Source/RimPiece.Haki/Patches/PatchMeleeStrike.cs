using System;
using HarmonyLib;
using Verse;
using RimWorld;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    /// <summary>Marks the damage of a hardened or infused pawn's melee strike as such, and adds what follows a strike that landed.</summary>
    [HarmonyPatch(typeof(Verb_MeleeAttackDamage), "ApplyMeleeDamageToTarget")]
    public static class PatchMeleeStrike
    {
        private static Pawn _attacker;
        private static Thing _victim;
        private static TargetInfo _place;
        private static UnityEngine.Vector3 _drawPos;

        public static bool IsRyuo { get; private set; }

        public static bool IsStriking(Pawn attacker, Thing victim) => _attacker == attacker && _victim == victim;

        public static void Prefix(Verb __instance, LocalTargetInfo target)
        {
            var attacker = __instance.CasterPawn;
            var haki = attacker?.GetComp<CompHaki>();
            if (haki == null || (!haki.IsHardened && !haki.IsInfused)) return;

            _attacker = attacker;
            _victim = target.Thing;
            // The strike could destroy the victim, so remember where it was
            _place = new TargetInfo(_victim.Position, _victim.Map);
            _drawPos = _victim.DrawPos;
            IsRyuo = haki.IsHardened && target.Thing is Pawn victim && haki.TryRyuo(victim.GetComp<CompHaki>());
        }

        public static void Postfix(LocalTargetInfo target, DamageWorker.DamageResult __result)
        {
            if (_attacker == null) return;

            // Cleared first, because what follows can deal damage of its own
            var haki = _attacker.GetComp<CompHaki>();
            var ryuo = IsRyuo;
            var place = _place;
            Clear();

            if (haki.IsInfused)
            {
                haki.ThrowStrike(_drawPos, place.Map, PatchMeleeClash.IsClash);
                if (target.Thing is Pawn) haki.KnockOutNearby(place.Cell, place.Map, HitKind.Melee);
            }

            if (haki.IsHardened && target.Thing is Pawn victim) haki.AfterStrike(victim, __result?.totalDamageDealt ?? 0f, ryuo);
        }

        public static Exception Finalizer(Exception __exception)
        {
            Clear();
            return __exception;
        }

        private static void Clear()
        {
            _attacker = null;
            _victim = null;
            _place = TargetInfo.Invalid;
            IsRyuo = false;
        }
    }
}

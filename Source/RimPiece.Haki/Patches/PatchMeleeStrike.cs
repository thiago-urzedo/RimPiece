using System;
using HarmonyLib;
using Verse;
using RimWorld;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    [HarmonyPatch(typeof(Verb_MeleeAttackDamage), "ApplyMeleeDamageToTarget")]
    public static class PatchMeleeStrike
    {
        private static Pawn _attacker;
        private static Thing _victim;
        private static TargetInfo _place;
        private static UnityEngine.Vector3 _drawPos;

        public static bool IsRyuo { get; private set; }

        public static bool IsStriking(Pawn attacker, Thing victim) => _attacker == attacker && _victim == victim;

        public static void Strike(Pawn attacker, Thing victim, DamageInfo dinfo)
        {
            try
            {
                Begin(attacker, victim);
                End(victim, victim.TakeDamage(dinfo));
            }
            finally
            {
                Clear();
            }
        }

        public static void Prefix(Verb __instance, LocalTargetInfo target)
        {
            Begin(__instance.CasterPawn, target.Thing);
        }

        public static void Postfix(LocalTargetInfo target, DamageWorker.DamageResult __result)
        {
            End(target.Thing, __result);
        }

        private static void Begin(Pawn attacker, Thing target)
        {
            var haki = attacker?.GetComp<CompHaki>();
            if (haki == null || (!haki.IsHardened && !haki.IsInfused)) return;

            _attacker = attacker;
            _victim = target;
            _place = new TargetInfo(_victim.Position, _victim.Map);
            _drawPos = _victim.DrawPos;
            IsRyuo = haki.IsHardened && target is Pawn victim && haki.TryRyuo(victim.GetComp<CompHaki>());
        }

        private static void End(Thing target, DamageWorker.DamageResult result)
        {
            if (_attacker == null) return;

            // Cleared first, because what follows can deal damage of its own
            var haki = _attacker.GetComp<CompHaki>();
            var ryuo = IsRyuo;
            var place = _place;
            Clear();

            if (haki.IsInfused)
            {
                if (!PatchMeleeClash.IsClash) haki.ThrowStrike(_drawPos, place.Map, HitKind.Melee);
                if (target is Pawn) haki.KnockOutNearby(place.Cell, place.Map, HitKind.Melee);
            }

            if (haki.IsHardened && target is Pawn victim) haki.AfterStrike(victim, result?.totalDamageDealt ?? 0f, ryuo);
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

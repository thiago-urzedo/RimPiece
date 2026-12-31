using RimWorld;
using Verse;
using Verse.AI;

namespace RimPiece.Core.Powers
{
    public static class EnemyPowers
    {
        public static bool ActsAlone(Pawn pawn)
        {
            return pawn.Faction == null || !pawn.Faction.IsPlayer;
        }

        public static Pawn TargetOf(Pawn pawn)
        {
            return pawn.mindState?.enemyTarget is Pawn target && target.Spawned && !target.Downed && target.Map == pawn.Map && target.HostileTo(pawn)
                ? target
                : null;
        }

        public static bool IsFighting(Pawn pawn, float range)
        {
            if (pawn.Downed) return false;

            var aimedAt = pawn.TargetCurrentlyAimingAt.Thing;
            if (aimedAt != null && aimedAt.HostileTo(pawn)) return true;

            var target = pawn.mindState?.enemyTarget;
            return target != null && target.Spawned && target.Map == pawn.Map && target.HostileTo(pawn)
                   && target.Position.InHorDistOf(pawn.Position, range);
        }

        public static bool CanCastAt(Ability ability, LocalTargetInfo target)
        {
            if (ability.Casting || !ability.CanCast.Accepted) return false;
            return CastsAtOnce(ability) || (ability.verb.ValidateTarget(target, showMessages: false) && ability.verb.CanHitTarget(target));
        }

        public static bool TryCast(Pawn pawn, Ability ability, LocalTargetInfo target)
        {
            if (pawn.CurJobDef?.abilityCasting == true || !CanCastAt(ability, target)) return false;

            if (CastsAtOnce(ability)) return ability.Activate(pawn, pawn);

            pawn.jobs.StartJob(ability.GetJob(target, target), JobCondition.InterruptForced);
            return true;
        }

        private static bool CastsAtOnce(Ability ability)
        {
            return ability.verb.verbProps.nonInterruptingSelfCast;
        }
    }
}

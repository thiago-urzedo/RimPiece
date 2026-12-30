using System.Linq;
using RimWorld;
using Verse;

namespace RimPiece.Core.Abilities
{
    public class VerbPropertiesLeap : VerbProperties
    {
        public ThingDef flyer;
    }

    public class VerbLeap : Verb_CastAbility
    {
        protected override bool TryCastShot()
        {
            if (currentTarget.HasThing && !currentTarget.Thing.Spawned || !ability.CanCast.Accepted) return false;

            var landing = LandingCell(CasterPawn, currentTarget);
            if (!landing.IsValid || !base.TryCastShot()) return false;
            return JumpUtility.DoJump(CasterPawn, landing, null, verbProps, ability, currentTarget, (verbProps as VerbPropertiesLeap)?.flyer);
        }

        public static IntVec3 LandingCell(Pawn user, LocalTargetInfo target)
        {
            var map = user.Map;
            var beside = target.Pawn != null ? GenAdj.CellsAdjacent8Way(target.Pawn) : GenAdj.CellsAdjacent8Way(target.Cell, Rot4.North, IntVec2.One).Prepend(target.Cell);
            var goal = target.Pawn != null ? user.Position : target.Cell;
            var cells = beside.Where(cell => JumpUtility.ValidJumpTarget(user, map, cell)
                && (cell == user.Position || cell.GetFirstPawn(map) == null)
                && GenSight.LineOfSight(user.Position, cell, map, skipFirstCell: true)).ToList();
            return cells.Count == 0 ? IntVec3.Invalid : cells.MinBy(cell => cell.DistanceToSquared(goal));
        }

        public static bool CanLand(Pawn user, LocalTargetInfo target, bool throwMessages)
        {
            if (target.IsValid && LandingCell(user, target).IsValid) return true;

            if (throwMessages) Messages.Message("No room to land there", user, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }
    }
}

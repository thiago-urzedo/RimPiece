using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Rivals
{
    public static class RivalDebugActions
    {
        [DebugAction("Rim Piece", "Raid with rival...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static List<DebugActionNode> Raid()
        {
            return RivalRaids.AllKinds.Select(kind => new DebugActionNode(kind.Label)
            {
                childGetter = () => new[] { RivalRaids.SmallestRaid, 3000f, RivalRaids.BiggestRaid }
                    .Where(points => points >= kind.MinPoints)
                    .Select(points => new DebugActionNode($"{points:F0} points", DebugActionType.Action, () => Start(kind, points)))
                    .ToList()
            }).ToList();
        }

        public static bool Start(RivalKind kind, float points)
        {
            if (!kind.Available)
            {
                Messages.Message($"No {kind.Label} can appear right now.", MessageTypeDefOf.RejectInput, historical: false);
                return false;
            }

            var parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, Find.CurrentMap);
            parms.forced = true;
            parms.points = points;
            parms.faction = Find.FactionManager.AllFactions
                .Where(faction => faction.def.humanlikeFaction && !faction.deactivated && !faction.temporary && faction.HostileTo(Faction.OfPlayer)
                                  && faction.def.pawnGroupMakers?.Any(maker => maker.kindDef == PawnGroupKindDefOf.Combat) == true
                                  && points >= faction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat))
                .RandomElementWithFallback();
            if (parms.faction == null)
            {
                Messages.Message("No hostile human faction can raid.", MessageTypeDefOf.RejectInput, historical: false);
                return false;
            }

            RivalRaids.ForcedKind = kind;
            try
            {
                return IncidentDefOf.RaidEnemy.Worker.TryExecute(parms);
            }
            finally
            {
                RivalRaids.ForcedKind = null;
            }
        }
    }
}

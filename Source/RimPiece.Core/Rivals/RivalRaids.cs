using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Rivals
{
    public static class RivalRaids
    {
        public const float SmallestRaid = 1500f;
        public const float BiggestRaid = 5000f;

        private const float LowestChance = 0.08f;
        private const float HighestChance = 0.20f;
        private const int WaitTicks = 15 * GenDate.TicksPerDay;

        private static readonly List<RivalKind> Kinds = new List<RivalKind>();
        private static readonly CombinedRival Combined = new CombinedRival(Kinds);

        public static RivalKind ForcedKind;

        private static IncidentParms _raid;
        private static RivalKind _kind;
        private static float _points;
        private static readonly List<string> Announcements = new List<string>();

        public static IEnumerable<RivalKind> AllKinds => Combined.Exists ? Kinds.Append(Combined) : Kinds;

        public static void Register(RivalKind kind)
        {
            Kinds.Add(kind);
        }

        public static float ChanceFor(float points)
        {
            return points < SmallestRaid ? 0f : Mathf.Lerp(LowestChance, HighestChance, StrengthOf(points));
        }

        private static float StrengthOf(float points)
        {
            return Mathf.InverseLerp(SmallestRaid, BiggestRaid, points);
        }

        public static void Begin(IncidentParms parms)
        {
            Forget();
            _raid = parms;
        }

        public static void Forget()
        {
            _raid = null;
            _kind = null;
            Announcements.Clear();
        }

        public static float TakePoints(float adjusted, float leastPoints)
        {
            if (_raid == null || _kind != null) return adjusted;

            _points = _raid.points;
            _kind = PickKind();
            return _kind == null ? adjusted : Mathf.Max(adjusted * (1f - _kind.RaidPointsShare), leastPoints);
        }

        private static RivalKind PickKind()
        {
            if (!_raid.faction.def.humanlikeFaction || _raid.raidAgeRestriction != null || _raid.quest != null) return null;
            if (ForcedKind != null) return ForcedKind;

            var wait = RivalTimer.Current;
            if (wait == null || Find.TickManager.TicksGame < wait.LastRivalTick + WaitTicks) return null;
            if (!Rand.Chance(ChanceFor(_points))) return null;

            return AllKinds.Where(kind => kind.Available && _points >= kind.MinPoints).TryRandomElementByWeight(kind => kind.Weight, out var picked)
                ? picked
                : null;
        }

        public static void Arrive(IncidentParms parms, List<Pawn> pawns)
        {
            if (_raid != parms || pawns == null) return;

            // The game can send raiders who escaped before in a new raid
            foreach (var pawn in pawns)
            {
                var kind = Combined.IsRival(pawn) ? Combined : Kinds.FirstOrDefault(other => other.IsRival(pawn));
                if (kind != null) Announce("A rival has returned!", kind, pawn);
            }

            if (_kind == null || Announcements.Count > 0) return;
            if (!pawns.Where(_kind.CanBe).TryRandomElementByWeight(pawn => pawn.kindDef.combatPower, out var rival)) return;

            _kind.Empower(rival, StrengthOf(_points));
            Announce("A rival is among them!", _kind, rival);
        }

        private static void Announce(string opening, RivalKind kind, Pawn rival)
        {
            Announcements.Add($"{opening} {kind.Describe(rival)}");
            if (RivalTimer.Current != null) RivalTimer.Current.LastRivalTick = Find.TickManager.TicksGame;
        }

        public static string LetterFor(IncidentParms parms)
        {
            return _raid == parms && Announcements.Count > 0 ? string.Join("\n\n", Announcements) : null;
        }
    }
}

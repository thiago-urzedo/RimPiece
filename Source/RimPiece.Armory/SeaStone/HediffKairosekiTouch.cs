using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Armory.SeaStone
{
    public class HediffKairosekiTouch : Hediff
    {
        public const int HitsToShutOff = 3;

        private const int MeleeTicks = 900;
        private const int BulletTicks = 5000;
        private const int CheckTicks = 30;

        private List<Hit> _hits = new List<Hit>();
        private Thing _lastAttacker;
        private int _lastTick = -1;

        public int Hits => _hits.Count;

        public override bool ShouldRemove => _hits.Count == 0;

        public override string LabelInBrackets =>
            Hits >= HitsToShutOff ? "Devil Fruit shut off" : $"{Hits} of {HitsToShutOff} hits";

        // One blow can deal damage more than once, so an attacker only counts once per tick
        public void Add(Thing attacker, BodyPartRecord lodgedIn)
        {
            var now = Find.TickManager.TicksGame;
            if (_lastTick == now && _lastAttacker == attacker) return;
            _lastTick = now;
            _lastAttacker = attacker;

            var before = Hits;
            _hits.Add(new Hit { Until = now + (lodgedIn == null ? MeleeTicks : BulletTicks), Part = lodgedIn });
            Refresh();

            if (!pawn.Spawned || Hits > HitsToShutOff || Hits <= before) return;
            MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, Hits == HitsToShutOff ? "Devil Fruit shut off!" : "Weakened", Color.white);
        }

        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            if (pawn.IsHashIntervalTick(CheckTicks, delta)) Refresh();
        }

        private void Refresh()
        {
            var now = Find.TickManager.TicksGame;
            _hits.RemoveAll(hit => now >= hit.Until || (hit.Part != null && !IsLodged(hit.Part)));

            var severity = Mathf.Clamp(Hits, 1, HitsToShutOff);
            if (!Mathf.Approximately(Severity, severity)) Severity = severity;
        }

        private bool IsLodged(BodyPartRecord part)
        {
            return pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>()
                .Any(wound => wound.Part == part && !wound.IsTended() && !wound.IsPermanent());
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref _hits, "hits", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && _hits == null) _hits = new List<Hit>();
        }

        private class Hit : IExposable
        {
            public int Until;
            public BodyPartRecord Part;

            public void ExposeData()
            {
                Scribe_Values.Look(ref Until, "until");
                Scribe_BodyParts.Look(ref Part, "part");
            }
        }
    }
}

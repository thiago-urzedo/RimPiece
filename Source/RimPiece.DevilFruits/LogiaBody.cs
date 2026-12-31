using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits
{
    public static class LogiaBody
    {
        private static Pawn _lastPawn;
        private static int _lastTick = -1;

        public static bool JustPassedThrough(Pawn pawn)
        {
            return _lastPawn == pawn && _lastTick == Find.TickManager.TicksGame;
        }

        public static bool Stops(Pawn victim, DamageInfo dinfo)
        {
            if (victim.Dead || dinfo.Amount <= 0f || dinfo.Def == null || !dinfo.Def.harmsHealth) return false;
            if (dinfo.Def == DamageDefOf.SurgicalCut || dinfo.Def.execution || !dinfo.Def.ExternalViolenceFor(victim)) return false;

            var fruit = FruitUtility.FruitOf(victim);
            if (fruit == null || FruitUtility.WhyPowerless(victim) != null) return false;
            if (fruit.Fruit.immuneTo.Contains(dinfo.Def)) return true;

            if (fruit.Fruit.fruitType != FruitType.Logia || victim.Downed) return false;
            if (HakiHits.CarriesHaki(dinfo, victim) || Kairoseki.IsMadeOf(dinfo)) return false;

            _lastPawn = victim;
            _lastTick = Find.TickManager.TicksGame;
            ShowPassing(victim, fruit);
            return true;
        }

        private static void ShowPassing(Pawn pawn, GeneDevilFruit fruit)
        {
            var fleck = fruit.Fruit.passThroughFleck;
            if (fleck == null || !pawn.Spawned || !pawn.Position.ShouldSpawnMotesAt(pawn.Map)) return;

            var data = FleckMaker.GetDataStatic(pawn.DrawPos + Gen.RandomHorizontalVector(0.25f), pawn.Map, fleck, Rand.Range(0.6f, 0.9f));
            data.rotation = Rand.Range(0f, 360f);
            pawn.Map.flecks.CreateFleck(data);
        }

        public static string Describe()
        {
            return "Ordinary attacks pass through this body without hurting it.\n\n" +
                   "It doesn't work against attacks strengthened by Haki or made with Kairoseki, in water, or while downed.";
        }
    }
}

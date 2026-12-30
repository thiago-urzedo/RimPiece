using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits
{
    /// <summary>Hits pass through a Logia user and cost them stamina instead, unless the hit carries Haki.</summary>
    public static class LogiaBody
    {
        private const float CostPerDamage = 0.5f;
        private const float CostLessPerLevel = 0.02f;
        private const float MinCost = 1f;

        private static Pawn _lastPawn;
        private static int _lastTick = -1;

        /// <summary>True right after a hit passed through this pawn.</summary>
        public static bool JustPassedThrough(Pawn pawn)
        {
            return _lastPawn == pawn && _lastTick == Find.TickManager.TicksGame;
        }

        public static float CostFactor(int level)
        {
            return CostPerDamage * (1f - level * CostLessPerLevel);
        }

        /// <summary>True when the hit does nothing. When the stamina runs out halfway, the hit is weakened instead.</summary>
        public static bool Stops(Pawn victim, ref DamageInfo dinfo)
        {
            if (victim.Dead || dinfo.Amount <= 0f || dinfo.Def == null || !dinfo.Def.harmsHealth) return false;
            // Surgery, executions, hunger and cold are not attacks
            if (dinfo.Def == DamageDefOf.SurgicalCut || dinfo.Def.execution || !dinfo.Def.ExternalViolenceFor(victim)) return false;

            var fruit = FruitUtility.FruitOf(victim);
            if (fruit == null || FruitUtility.InWater(victim)) return false;
            if (fruit.Fruit.immuneTo.Contains(dinfo.Def)) return true;

            // A user who is knocked out can't keep their body changed
            if (fruit.Fruit.fruitType != FruitType.Logia || victim.Downed || fruit.Stamina.Current <= 0f) return false;
            if (HakiHits.CarriesHaki(dinfo, victim)) return false;

            var cost = Mathf.Max(MinCost, dinfo.Amount * CostFactor(fruit.Level));
            if (!fruit.Stamina.TrySpend(cost))
            {
                dinfo.SetAmount(dinfo.Amount * (1f - fruit.Stamina.Current / cost));
                fruit.Stamina.Empty();
                return false;
            }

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

        public static string Describe(GeneDevilFruit fruit)
        {
            return "Attacks pass through this body and cost fruit stamina instead.\n\n" +
                   $"Cost: {CostFactor(fruit.Level):0.00} stamina for each point of damage\n\n" +
                   "It doesn't work against attacks strengthened by Haki, in water, while downed, or without stamina.";
        }
    }
}

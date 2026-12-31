using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits
{
    public static class FruitUtility
    {
        private const float ExplosionRadius = 1.5f;
        private const int ExplosionDamage = 50;

        private static Dictionary<GeneDef, ThingDef> _itemsByGene;

        public static List<GeneDevilFruit> FruitsOf(Pawn pawn)
        {
            return pawn?.genes == null
                ? new List<GeneDevilFruit>()
                : pawn.genes.GenesListForReading.OfType<GeneDevilFruit>().ToList();
        }

        public static GeneDevilFruit FruitOf(Pawn pawn)
        {
            if (pawn?.genes == null) return null;
            foreach (var gene in pawn.genes.GenesListForReading)
            {
                if (gene is GeneDevilFruit fruit && fruit.Active) return fruit;
            }

            return null;
        }

        public static bool IsFruit(GeneDef gene)
        {
            return typeof(GeneDevilFruit).IsAssignableFrom(gene.geneClass);
        }

        public static IEnumerable<ThingDef> AllItems => ItemsByGene.Values;

        public static ThingDef ItemOf(GeneDef gene)
        {
            return ItemsByGene.TryGetValue(gene, out var item) ? item : null;
        }

        private static Dictionary<GeneDef, ThingDef> ItemsByGene => _itemsByGene ??= DefDatabase<ThingDef>.AllDefs
            .Where(def => def.GetModExtension<FruitItemExtension>()?.gene != null)
            .ToDictionary(def => def.GetModExtension<FruitItemExtension>().gene);

        public static bool InWater(Pawn pawn)
        {
            return pawn.Spawned && !pawn.Flying && pawn.Position.GetTerrain(pawn.Map).IsWater;
        }

        public static string WhyPowerless(Pawn pawn)
        {
            if (InWater(pawn)) return "The sea takes away the fruit's power";
            return Kairoseki.ShutsOff(pawn) ? "Kairoseki shuts off the fruit's power" : null;
        }

        public static bool InDeepWater(Pawn pawn)
        {
            if (!InWater(pawn)) return false;

            var affordances = pawn.Position.GetTerrain(pawn.Map).affordances;
            return affordances == null || !affordances.Any(affordance => affordance.defName == "ShallowWater");
        }

        public static float XpFor(Pawn user, Pawn victim)
        {
            if (victim == user || victim.Dead || victim.Downed || victim.IsPrisonerOfColony) return 0f;
            if (victim.Faction != null && victim.Faction == user.Faction) return 0f;
            return Mathf.Clamp(victim.kindDef.combatPower * 0.5f, 10f, 50f);
        }

        public static void Explode(Pawn pawn)
        {
            if (pawn.Dead) return;

            if (pawn.Spawned)
            {
                MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "GREED KILLS!", Color.red);
                GenExplosion.DoExplosion(pawn.Position, pawn.Map, ExplosionRadius, DamageDefOf.Bomb, pawn, ExplosionDamage, 2f);
            }

            if (PawnUtility.ShouldSendNotificationAbout(pawn))
            {
                Messages.Message($"{pawn.LabelShort} took in a second Devil Fruit, and their body couldn't hold both.", pawn,
                    MessageTypeDefOf.NegativeEvent);
            }

            if (!pawn.Dead) pawn.Kill(null);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Powers;
using RimPiece.Core.Rivals;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using RimPiece.DevilFruits.World;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Rivals
{
    public class FruitRival : RivalKind
    {
        private const float MeleeWeaponChance = 0.7f;

        private static readonly IntRange Levels = new IntRange(8, 14);

        public override string Label => "Devil Fruit rival";
        public override float MinPoints => 2500f;
        public override float Weight => 0.15f;
        public override float RaidPointsShare => 0.20f;
        public override bool CanCombine => true;

        public override bool Available => FreeFruits.Any();

        private static IEnumerable<ThingDef> FreeFruits => DevilFruitWorld.Current == null
            ? Enumerable.Empty<ThingDef>()
            : FruitUtility.AllItems.Where(item => GeneOf(item).GetModExtension<FruitGeneExtension>().rivalsCanHaveIt
                                                  && DevilFruitWorld.Current.IsFree(item));

        private static GeneDef GeneOf(ThingDef item)
        {
            return item.GetModExtension<FruitItemExtension>().gene;
        }

        public override bool CanBe(Pawn pawn)
        {
            return base.CanBe(pawn) && pawn.equipment != null && FruitUtility.FruitsOf(pawn).Count == 0;
        }

        public override void Empower(Pawn pawn, float strength)
        {
            if (!FreeFruits.TryRandomElement(out var item)) return;
            if (!(pawn.genes.AddGene(GeneOf(item), xenogene: true) is GeneDevilFruit fruit)) return;

            fruit.MakeOriginal();
            fruit.BecomeRival(LevelFor(Levels, strength));
            DevilFruitWorld.Current.Track(item, pawn);
            if (fruit.Fruit.fruitType == FruitType.Zoan) PrepareForMelee(pawn);
        }

        private static void PrepareForMelee(Pawn pawn)
        {
            RivalWeapons.TrainMelee(pawn);
            if (pawn.equipment.Primary?.def.IsMeleeWeapon == true) return;

            pawn.equipment.DestroyAllEquipment();
            if (Rand.Chance(MeleeWeaponChance)) RivalWeapons.GiveMelee(pawn, def => 1f);
        }

        public override bool IsRival(Pawn pawn)
        {
            return FruitUtility.FruitOf(pawn)?.IsRival == true;
        }

        public override string Describe(Pawn pawn)
        {
            var fruit = FruitUtility.FruitOf(pawn);
            return $"{pawn.LabelShortCap} has the power of a {fruit.Fruit.fruitType} Devil Fruit. {Hint(fruit.Fruit.fruitType)} {Weaknesses(fruit)} Fruit level: {fruit.Level}.";
        }

        private static string Hint(FruitType type)
        {
            switch (type)
            {
                case FruitType.Logia: return "Their body can turn into an element.";
                case FruitType.Zoan: return "They can turn into a beast, and are most dangerous up close.";
                default: return "Their body or their touch has a strange ability.";
            }
        }

        private static string Weaknesses(GeneDevilFruit fruit)
        {
            var ways = new List<string> { "water" };
            if (Kairoseki.HitCheck != null) ways.Add("Kairoseki");
            if (fruit.Fruit.fruitType != FruitType.Logia) return $"{ways.ToCommaList(useAnd: true).CapitalizeFirst()} can shut off this power.";

            if (HakiHits.Check != null) ways.Add("Haki");
            return $"Ordinary attacks pass through their body, but {ways.ToCommaList(useAnd: true)} can get around that.";
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using RimPiece.DevilFruits.Genes;
using RimPiece.DevilFruits.Hediffs;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    /// <summary>The rules of Kibi Dango, shared by the single dango and the Feast.</summary>
    public static class KibiDango
    {
        // Calming manhunters comes with the dango itself, so it isn't in the gene's ability list
        public const int CalmLevel = 5;

        private const float MinCost = 20f;
        private const float CostPerPower = 0.4f;

        private const float BaseDays = 10f;
        private const float DaysPerLevel = 0.05f;

        /// <summary>Stronger animals need more stamina, so the strongest wait until the user has levelled up.</summary>
        public static float CostFor(Pawn animal)
        {
            return Mathf.Max(MinCost, animal.kindDef.combatPower * CostPerPower);
        }

        public static float DaysFor(Pawn animal, int level)
        {
            var days = BaseDays * 100f / Mathf.Max(1f, animal.kindDef.combatPower) * (1f + level * DaysPerLevel);
            return Mathf.Clamp(days, 1f, 30f);
        }

        public static int MaxAnimals(int level)
        {
            return 2 + level / 2;
        }

        public static List<Pawn> AnimalsOf(Pawn master)
        {
            if (!master.Spawned) return new List<Pawn>();
            return master.Map.mapPawns.AllPawnsSpawned.Where(pawn => ControlOf(pawn)?.master == master).ToList();
        }

        public static HediffKibiDango ControlOf(Pawn animal)
        {
            return animal.health.hediffSet.GetFirstHediffOfDef(FruitDefOf.RimPieceKibiDangoControl) as HediffKibiDango;
        }

        /// <summary>A dango lets any animal learn to guard and attack, also after it decided to stay.</summary>
        public static bool MadeSmarter(Pawn animal)
        {
            var hediffs = animal?.health?.hediffSet;
            return hediffs != null && (hediffs.HasHediff(FruitDefOf.RimPieceKibiDangoControl)
                                       || hediffs.HasHediff(FruitDefOf.RimPieceKibiDangoLoyalty));
        }

        /// <summary>Why this pawn can't be given a dango, or null when it can. Stamina is checked separately.</summary>
        public static string WhyNot(GeneDevilFruit fruit, Pawn animal)
        {
            if (animal == null || animal.Dead || !animal.RaceProps.Animal) return "Must target an animal";
            if (animal.Faction != null && !animal.Faction.HostileTo(fruit.pawn.Faction)) return "This animal already belongs to someone";
            if (animal.InMentalState && fruit.Level < CalmLevel) return $"Calming an enraged animal needs fruit level {CalmLevel}";
            if (AnimalsOf(fruit.pawn).Count >= MaxAnimals(fruit.Level)) return $"Can't control more than {MaxAnimals(fruit.Level)} animals at this level";
            return null;
        }

        /// <summary>Puts the animal under the user's control and returns the XP for it.</summary>
        public static float Feed(GeneDevilFruit fruit, Pawn animal)
        {
            var user = fruit.pawn;
            var days = DaysFor(animal, fruit.Level);

            if (animal.InMentalState) animal.MentalState.RecoverFromState();
            InteractionWorker_RecruitAttempt.DoRecruit(user, animal);

            // Before the training, because the dango is what makes the animal able to learn it
            var control = (HediffKibiDango)animal.health.AddHediff(FruitDefOf.RimPieceKibiDangoControl);
            control.master = user;
            control.Train();
            control.TryGetComp<HediffComp_Disappears>().SetDuration(Mathf.RoundToInt(days * GenDate.TicksPerDay));

            MoteMaker.ThrowText(animal.DrawPos, animal.Map, $"{days:0.0} days", Color.cyan);
            FleckMaker.ThrowMicroSparks(animal.DrawPos, animal.Map);

            return Mathf.Clamp(animal.kindDef.combatPower, 10f, 100f);
        }
    }

    /// <summary>Feeds one animal.</summary>
    public class CompAbilityKibiDango : CompAbilityFruit
    {
        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            var reason = WhyNotFeed(target.Pawn);
            if (reason == null) return base.Valid(target, throwMessages);

            if (throwMessages) Messages.Message(reason, User, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        private string WhyNotFeed(Pawn animal)
        {
            var reason = KibiDango.WhyNot(Fruit, animal);
            if (reason != null) return reason;

            var cost = KibiDango.CostFor(animal);
            return Fruit.Stamina.Current < cost ? $"Not enough fruit stamina: needs {cost:F0}" : null;
        }

        public override string ExtraLabelMouseAttachment(LocalTargetInfo target)
        {
            var animal = target.Pawn;
            if (animal == null) return null;

            return WhyNotFeed(animal)
                   ?? $"{KibiDango.CostFor(animal):F0} stamina, {KibiDango.DaysFor(animal, Fruit.Level):0.0} days";
        }

        protected override float Use(LocalTargetInfo target)
        {
            var animal = target.Pawn;
            if (WhyNotFeed(animal) != null || !Fruit.Stamina.TrySpend(KibiDango.CostFor(animal))) return 0f;
            return KibiDango.Feed(Fruit, animal);
        }

        public override string ExtraTooltipPart()
        {
            var level = Fruit?.Level ?? 0;
            return $"Stamina cost: {Cost:F0} or more, higher for stronger animals\n" +
                   $"Animals under control: {KibiDango.AnimalsOf(User).Count} / {KibiDango.MaxAnimals(level)}";
        }
    }

    /// <summary>Feeds every animal around the target, each for less stamina than a single dango.</summary>
    public class CompAbilityKibiFeast : CompAbilityFruit
    {
        private const float Radius = 5.9f;
        private const float CostFactor = 0.6f;

        protected override float Use(LocalTargetInfo target)
        {
            var xp = 0f;
            foreach (var animal in Eligible(target.Cell))
            {
                // Checked one by one, because each fed animal uses up a place and stamina
                if (KibiDango.WhyNot(Fruit, animal) != null) continue;
                if (!Fruit.Stamina.TrySpend(KibiDango.CostFor(animal) * CostFactor)) continue;
                xp += KibiDango.Feed(Fruit, animal);
            }

            return xp;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            if (Eligible(target.Cell).Any()) return base.Valid(target, throwMessages);

            if (throwMessages) Messages.Message("No animals there to feed", User, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        private List<Pawn> Eligible(IntVec3 center)
        {
            return GenRadial.RadialDistinctThingsAround(center, User.Map, Radius, true).OfType<Pawn>()
                .Where(pawn => KibiDango.WhyNot(Fruit, pawn) == null).ToList();
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            GenDraw.DrawRadiusRing(target.Cell, Radius);
        }

        public override string ExtraTooltipPart()
        {
            return $"Stamina cost: {CostFactor:P0} of a normal Kibi Dango for each animal";
        }
    }

    /// <summary>Makes the user's dango animals fight harder for a while.</summary>
    public class CompAbilityKibiRally : CompAbilityFruit
    {
        private const float XpPerAnimal = 20f;

        public override bool GizmoDisabled(out string reason)
        {
            if (base.GizmoDisabled(out reason)) return true;
            if (KibiDango.AnimalsOf(User).Count == 0) reason = "No animals under Kibi Dango control here";
            return reason != null;
        }

        protected override float Use(LocalTargetInfo target)
        {
            var animals = KibiDango.AnimalsOf(User);
            if (animals.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            foreach (var animal in animals)
            {
                // Replaced instead of added again, so the time starts over
                var old = animal.health.hediffSet.GetFirstHediffOfDef(FruitDefOf.RimPieceKibiRally);
                if (old != null) animal.health.RemoveHediff(old);

                animal.health.AddHediff(FruitDefOf.RimPieceKibiRally);
                FleckMaker.ThrowMicroSparks(animal.DrawPos, animal.Map);
            }

            // Only a real fight teaches anything
            return GenHostility.AnyHostileActiveThreatToPlayer(User.Map) ? animals.Count * XpPerAnimal : 0f;
        }
    }
}

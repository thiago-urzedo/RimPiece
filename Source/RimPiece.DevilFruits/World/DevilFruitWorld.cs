using System.Collections.Generic;
using System.Linq;
using RimPiece.DevilFruits.Defs;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.World
{
    public class DevilFruitWorld : GameComponent
    {
        public const int TicksInBody = GenDate.TicksPerDay;

        private const int CheckInterval = 250;
        private const float NearbyChance = 0.4f;
        private const float StrangeFruitDays = GenDate.DaysPerYear;

        private static readonly IntRange WaitDays = new IntRange(10, 20);

        private static List<ThingDef> _ordinaryFruits;

        private List<DevilFruitHolder> _holders = new List<DevilFruitHolder>();
        private Dictionary<ThingDef, int> _waitingUntil = new Dictionary<ThingDef, int>();

        public DevilFruitWorld(Game game)
        {
        }

        public static DevilFruitWorld Current => Verse.Current.Game?.GetComponent<DevilFruitWorld>();

        public IReadOnlyList<DevilFruitHolder> Holders => _holders;

        private static List<ThingDef> OrdinaryFruits => _ordinaryFruits ??= DefDatabase<ThingDef>.AllDefs
            .Where(def => def.HasModExtension<OrdinaryFruitExtension>()).ToList();

        public void Track(ThingDef fruit, Thing holder)
        {
            if (fruit == null) return;
            for (var i = 0; i < _holders.Count; i++)
            {
                if (_holders[i].Thing == holder && _holders[i].Fruit == fruit) return;
            }

            _holders.Add(new DevilFruitHolder { Fruit = fruit, Thing = holder });
            _waitingUntil.Remove(fruit);
        }

        public bool IsTracked(Thing thing)
        {
            return _holders.Any(holder => holder.Thing == thing);
        }

        public bool IsFree(ThingDef fruit)
        {
            if (_holders.Any(holder => holder.Fruit == fruit)) return false;
            return !_waitingUntil.TryGetValue(fruit, out var tick) || Find.TickManager.TicksGame >= tick;
        }

        public Thing TakeFree()
        {
            return FruitUtility.AllItems.Where(IsFree).TryRandomElement(out var fruit) ? Make(fruit) : null;
        }

        public void EndWaiting()
        {
            _waitingUntil.Clear();
        }

        private Thing Make(ThingDef fruit)
        {
            var thing = ThingMaker.MakeThing(fruit);
            Track(fruit, thing);
            return thing;
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % CheckInterval != 0) return;

            CheckHolders();
            if (Rand.MTBEventOccurs(StrangeFruitDays, GenDate.TicksPerDay, CheckInterval)) StartStrangeFruit();
        }

        public void CheckHolders()
        {
            List<DevilFruitHolder> gone = null;
            foreach (var holder in _holders)
            {
                holder.RememberPlace();
                if (holder.IsGone(TicksInBody)) (gone ??= new List<DevilFruitHolder>()).Add(holder);
            }

            if (gone == null) return;
            _holders.RemoveAll(gone.Contains);
            foreach (var holder in gone) Release(holder);
        }

        private void Release(DevilFruitHolder holder)
        {
            var user = holder.Thing as Pawn;
            var died = user != null && holder.DiedAt >= 0;
            var power = holder.Power;
            if (power != null) user.genes.RemoveGene(power);
            else if (holder.Thing != null && user == null && !holder.Thing.Destroyed) holder.Thing.Destroy();

            if (_holders.Any(other => other.Fruit == holder.Fruit)) return;

            if (died && Rand.Chance(NearbyChance) && Find.Maps.Contains(holder.Map))
            {
                var ordinary = OrdinaryFruitsOn(holder.Map).OrderBy(thing => thing.Position.DistanceToSquared(holder.Cell)).FirstOrDefault();
                if (ordinary != null)
                {
                    var reborn = TakeOver(ordinary, holder.Fruit, out var label);
                    Find.LetterStack.ReceiveLetter("Devil Fruit reborn",
                        $"The power of the {holder.Fruit.label} has left the body of {user.LabelShort} and taken over some {label} nearby. It is a Devil Fruit again, waiting for a new user.",
                        LetterDefOf.PositiveEvent, reborn);
                    return;
                }
            }

            _waitingUntil[holder.Fruit] = Find.TickManager.TicksGame + WaitDays.RandomInRange * GenDate.TicksPerDay;
            if (died && Find.Maps.Contains(holder.Map))
            {
                Messages.Message($"The power of the {holder.Fruit.label} has left the body of {user.LabelShort}. It will be reborn somewhere in the world.",
                    user.Corpse, MessageTypeDefOf.NeutralEvent);
            }
        }

        private static IEnumerable<Thing> OrdinaryFruitsOn(Map map)
        {
            return OrdinaryFruits.SelectMany(def => map.listerThings.ThingsOfDef(def))
                .Where(thing => thing.Spawned && !thing.Position.Fogged(map));
        }

        private Thing TakeOver(Thing ordinary, ThingDef fruit, out string label)
        {
            var map = ordinary.Map;
            var cell = ordinary.Position;
            var forbidden = ordinary.IsForbidden(Faction.OfPlayer);
            label = ordinary.def.label;

            ordinary.SplitOff(1).Destroy();
            GenPlace.TryPlaceThing(Make(fruit), cell, map, ThingPlaceMode.Near, out var placed);
            placed.SetForbidden(forbidden, warnOnFail: false);
            return placed;
        }

        public bool CanHaveStrangeFruit(Map map)
        {
            return FruitUtility.AllItems.Any(IsFree) && OrdinaryFruitsOn(map).Any();
        }

        public Thing MakeStrangeFruit(Map map)
        {
            if (!OrdinaryFruitsOn(map).TryRandomElement(out var ordinary)
                || !FruitUtility.AllItems.Where(IsFree).TryRandomElement(out var fruit)) return null;

            return TakeOver(ordinary, fruit, out _);
        }

        private static void StartStrangeFruit()
        {
            var incident = FruitDefOf.RimPieceStrangeFruit;
            if (!Find.Maps.Where(map => map.IsPlayerHome).TryRandomElement(out var home)) return;

            var parms = StorytellerUtility.DefaultParmsNow(incident.category, home);
            if (incident.Worker.CanFireNow(parms)) incident.Worker.TryExecute(parms);
        }

        public string TimeLeftIn(Pawn pawn)
        {
            foreach (var holder in _holders)
            {
                if (holder.Thing != pawn || !pawn.Dead) continue;

                var left = holder.DiedAt < 0 ? TicksInBody : Mathf.Max(0, holder.DiedAt + TicksInBody - Find.TickManager.TicksGame);
                return $"{holder.Fruit.LabelCap} leaves the body in {left.ToStringTicksToPeriod()}";
            }

            return null;
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving) _holders.RemoveAll(holder => holder.Fruit == null);

            Scribe_Collections.Look(ref _holders, "devilFruitHolders", LookMode.Deep);
            Scribe_Collections.Look(ref _waitingUntil, "devilFruitsWaiting", LookMode.Def, LookMode.Value);

            if (Scribe.mode != LoadSaveMode.PostLoadInit) return;
            _holders ??= new List<DevilFruitHolder>();
            _waitingUntil ??= new Dictionary<ThingDef, int>();
            _holders.RemoveAll(holder => holder?.Fruit == null);
        }
    }
}

using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Hediffs
{
    /// <summary>
    /// On an animal that ate a Kibi Dango. When its time runs out the animal stays for good or leaves.
    /// If its master dies first, it goes berserk instead.
    /// </summary>
    public class HediffKibiDango : HediffWithComps
    {
        private const float StayChance = 0.5f;

        // Far above 1, because the game lowers it for every bond the master already has
        private const float BondChance = 1000000f;

        public Pawn master;

        private bool _masterDied;
        private bool _trained;

        // Something else may have taken the animal in the meantime, such as a trader
        private bool StillOurs => !pawn.Dead && pawn.Faction != null && pawn.Faction.IsPlayer;

        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            // Off the map, there is nothing to attack yet
            if (!pawn.Spawned || !pawn.IsHashIntervalTick(250, delta)) return;

            // The game may forget a pawn that has been dead for long
            if (master == null || master.Dead) GoBerserk();
            // Animals fed before every animal could be trained
            else if (!_trained && StillOurs) Train();
        }

        public void Train()
        {
            _trained = true;
            if (pawn.training == null || pawn.playerSettings == null) return;

            Teach(TrainableDefOf.Obedience);
            Teach(TrainableDefOf.Release);

            if (!pawn.training.HasLearned(TrainableDefOf.Obedience)) return;
            pawn.playerSettings.Master = master;
            pawn.playerSettings.followDrafted = true;
        }

        private void Teach(TrainableDef trainable)
        {
            if (!pawn.training.CanAssignToTrain(trainable).Accepted) return;
            pawn.training.SetWantedRecursive(trainable, true);
            pawn.training.Train(trainable, master, true);
        }

        private void GoBerserk()
        {
            // Set first, because removing this calls PostRemoved right away
            _masterDied = true;
            var animal = pawn;
            var ours = StillOurs;
            animal.health.RemoveHediff(this);
            if (!ours) return;

            animal.SetFaction(null);
            animal.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, forced: true);
            Messages.Message($"{animal.LabelShortCap} went berserk after the death of {master?.LabelShort ?? "its master"}!", animal,
                MessageTypeDefOf.NegativeEvent);
        }

        public override void PostRemoved()
        {
            base.PostRemoved();
            if (_masterDied || !StillOurs) return;

            if (Rand.Chance(StayChance))
            {
                Messages.Message($"{pawn.LabelShortCap} has grown attached to {master?.LabelShort ?? "the colony"} and is now permanently tamed!",
                    pawn, MessageTypeDefOf.PositiveEvent);

                // Keeps its training, and bonds unless the master can't bond, such as a psychopath
                pawn.health.AddHediff(FruitDefOf.RimPieceKibiDangoLoyalty);
                if (master != null && !master.Dead) RelationsUtility.TryDevelopBondRelation(master, pawn, BondChance);
                return;
            }

            pawn.SetFaction(null);
            Messages.Message($"{pawn.LabelShortCap} broke free from Kibi Dango control and returned to the wild.", pawn,
                MessageTypeDefOf.NeutralEvent);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref master, "master", saveDestroyedThings: true);
            Scribe_Values.Look(ref _trained, "trained");
        }
    }
}

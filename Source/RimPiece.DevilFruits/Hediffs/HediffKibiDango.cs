using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.Hediffs
{
    public class HediffKibiDango : HediffWithComps
    {
        private const float StayChance = 0.5f;

        // Far above 1, because the game lowers it for every bond the master already has
        private const float BondChance = 1000000f;

        public Pawn master;

        private bool _masterDied;
        private bool _trained;

        private bool StillOurs => !pawn.Dead && pawn.Faction != null && pawn.Faction.IsPlayer;

        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            if (!pawn.Spawned || !pawn.IsHashIntervalTick(250, delta)) return;

            if (master == null || master.Dead) GoBerserk();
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

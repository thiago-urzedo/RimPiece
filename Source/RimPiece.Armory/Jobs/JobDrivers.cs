using System.Collections.Generic;
using RimPiece.Armory.SeaStone;
using Verse;
using Verse.AI;

namespace RimPiece.Armory.Jobs
{
    public class JobDriverPutHandcuffs : JobDriver
    {
        private const int WorkTicks = 120;

        private Pawn Target => (Pawn)job.targetA.Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, errorOnFailed: errorOnFailed) && pawn.Reserve(job.targetB, job, stackCount: 1, errorOnFailed: errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOnDestroyedOrNull(TargetIndex.B);
            this.FailOn(() => !Handcuffs.CanPutOn(Target));
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.B);
            yield return Toils_Haul.StartCarryThing(TargetIndex.B);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.WaitWith(TargetIndex.A, WorkTicks, useProgressBar: true, maintainPosture: true, maintainSleep: true);
            yield return Toils_General.Do(() =>
            {
                if (!(pawn.carryTracker.CarriedThing is Handcuffs handcuffs)) return;
                pawn.carryTracker.innerContainer.Remove(handcuffs);
                Target.apparel.Wear(handcuffs, dropReplacedApparel: true, locked: true);
            });
        }
    }

    public class JobDriverTakeHandcuffs : JobDriver
    {
        private const int WorkTicks = 120;

        private Pawn Target => (Pawn)job.targetA.Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, errorOnFailed: errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => !Handcuffs.CanTakeOff(Target));
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.WaitWith(TargetIndex.A, WorkTicks, useProgressBar: true, maintainPosture: true, maintainSleep: true);
            yield return Toils_General.Do(() => Handcuffs.TakeOff(Target));
        }
    }

    public class JobDriverLoadRounds : JobDriver
    {
        private const int WorkTicks = 240;

        private CompKairosekiRounds Weapon => pawn.equipment?.Primary?.GetComp<CompKairosekiRounds>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, stackCount: 1, errorOnFailed: errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOn(() => Weapon == null || Weapon.Loaded);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
            yield return Toils_General.Wait(WorkTicks).WithProgressBarToilDelay(TargetIndex.A);
            yield return Toils_General.Do(() =>
            {
                TargetThingA.SplitOff(1).Destroy();
                Weapon.Loaded = true;
            });
        }
    }
}

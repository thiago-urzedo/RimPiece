using RimPiece.Armory.SeaStone;
using RimPiece.Core.Powers;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimPiece.Armory.Jobs
{
    public class FloatMenuOptionHandcuffs : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;
        protected override bool Undrafted => true;
        protected override bool Multiselect => false;
        protected override bool RequiresManipulation => true;

        protected override FloatMenuOption GetSingleOptionFor(Pawn target, FloatMenuContext context)
        {
            var pawn = context.FirstSelectedPawn;
            Job job;
            string label;

            if (Handcuffs.CanTakeOff(target))
            {
                job = JobMaker.MakeJob(ArmoryDefOf.RimPieceTakeHandcuffs, target);
                label = $"Take the Kairoseki handcuffs off {target.LabelShort}";
            }
            else
            {
                if (!Handcuffs.CanPutOn(target)) return null;

                var handcuffs = GenClosest.ClosestThingReachable(target.Position, target.Map,
                    ThingRequest.ForDef(ArmoryDefOf.RimPieceKairosekiHandcuffs), PathEndMode.ClosestTouch, TraverseParms.For(pawn),
                    validator: thing => !thing.IsForbidden(pawn) && pawn.CanReserve(thing));
                if (handcuffs == null) return null;

                job = JobMaker.MakeJob(ArmoryDefOf.RimPiecePutHandcuffs, target, handcuffs);
                job.count = 1;
                label = $"Put Kairoseki handcuffs on {target.LabelShort}";
                if (Ryuo.IsKnownBy(target)) label += " (knows Ryuo and can break them)";
            }

            if (!pawn.CanReach(target, PathEndMode.Touch, Danger.Deadly)) return new FloatMenuOption($"{label}: no path", null);

            return FloatMenuUtility.DecoratePrioritizedTask(
                new FloatMenuOption(label, () => pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc)), pawn, target);
        }
    }

    public class FloatMenuOptionLoadRounds : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;
        protected override bool Undrafted => true;
        protected override bool Multiselect => false;
        protected override bool RequiresManipulation => true;

        protected override FloatMenuOption GetSingleOptionFor(Thing rounds, FloatMenuContext context)
        {
            if (rounds.def != ArmoryDefOf.RimPieceKairosekiRounds) return null;

            var pawn = context.FirstSelectedPawn;
            var weapon = pawn.equipment?.Primary;
            var comp = weapon?.GetComp<CompKairosekiRounds>();

            string problem = null;
            if (weapon == null) problem = "no weapon equipped";
            else if (comp == null) problem = $"they don't fit the {weapon.LabelNoCount}";
            else if (comp.Loaded) problem = "this weapon already has them";
            else if (!pawn.CanReach(rounds, PathEndMode.ClosestTouch, Danger.Deadly)) problem = "no path";
            if (problem != null) return new FloatMenuOption($"Cannot load Kairoseki rounds: {problem}", null);

            return FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption($"Load Kairoseki rounds into the {weapon.LabelNoCount}", () =>
            {
                rounds.SetForbidden(false, warnOnFail: false);
                pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(ArmoryDefOf.RimPieceLoadKairosekiRounds, rounds), JobTag.Misc);
            }), pawn, rounds);
        }
    }
}

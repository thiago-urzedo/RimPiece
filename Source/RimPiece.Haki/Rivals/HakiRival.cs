using RimPiece.Core.Rivals;
using RimPiece.Haki.Components;
using Verse;

namespace RimPiece.Haki.Rivals
{
    public class HakiRival : RivalKind
    {
        private static readonly IntRange Levels = new IntRange(20, 30);

        public override string Label => "Haki rival";
        public override float MinPoints => RivalRaids.SmallestRaid;
        public override float Weight => 0.45f;
        public override float RaidPointsShare => 0.15f;
        public override bool CanCombine => true;

        public override bool CanBe(Pawn pawn)
        {
            return base.CanBe(pawn) && pawn.GetComp<CompHaki>() is CompHaki haki && !haki.IsConqueror;
        }

        public override void Empower(Pawn pawn, float strength)
        {
            pawn.GetComp<CompHaki>().BecomeRival(LevelFor(Levels, strength), conqueror: false);
        }

        public override bool IsRival(Pawn pawn)
        {
            return pawn.GetComp<CompHaki>() is CompHaki haki && haki.IsRival && !haki.IsConqueror;
        }

        public override string Describe(Pawn pawn)
        {
            var haki = pawn.GetComp<CompHaki>();
            return $"{pawn.LabelShortCap} is a powerful Haki user, {haki.RivalStyle}. Combined Haki level: {haki.ConquerorLevel}.";
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimPiece.Core.Rivals
{
    public class CombinedRival : RivalKind
    {
        private readonly IReadOnlyList<RivalKind> _kinds;

        public CombinedRival(IReadOnlyList<RivalKind> kinds)
        {
            _kinds = kinds;
        }

        private IEnumerable<RivalKind> Parts => _kinds.Where(kind => kind.CanCombine);

        public bool Exists => Parts.Count() > 1;

        public override string Label => "Haki and Devil Fruit rival";
        public override float MinPoints => RivalRaids.BiggestRaid;
        public override float Weight => 0.10f;
        public override float RaidPointsShare => 0.30f;

        public override bool Available => Exists && Parts.All(kind => kind.Available);

        public override bool CanBe(Pawn pawn)
        {
            return Parts.All(kind => kind.CanBe(pawn));
        }

        public override void Empower(Pawn pawn, float strength)
        {
            foreach (var kind in Parts) kind.Empower(pawn, strength);
        }

        public override bool IsRival(Pawn pawn)
        {
            return Exists && Parts.All(kind => kind.IsRival(pawn));
        }

        public override string Describe(Pawn pawn)
        {
            return string.Join(" ", Parts.Select(kind => kind.Describe(pawn)));
        }
    }
}

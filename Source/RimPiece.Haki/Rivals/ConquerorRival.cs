using RimPiece.Core.Rivals;
using RimPiece.Haki.Components;
using Verse;

namespace RimPiece.Haki.Rivals
{
    public class ConquerorRival : RivalKind
    {
        private const float BluntWeaponChance = 0.5f;

        public override string Label => "Conqueror rival";
        public override float MinPoints => 3000f;
        public override float Weight => 0.30f;
        public override float RaidPointsShare => 0.20f;

        public override bool CanBe(Pawn pawn)
        {
            return base.CanBe(pawn) && pawn.equipment != null && pawn.GetComp<CompHaki>() != null;
        }

        public override void Empower(Pawn pawn, float strength)
        {
            pawn.GetComp<CompHaki>().BecomeRival(CompHaki.InfusionLevel, conqueror: true);
            if (!Rand.Chance(BluntWeaponChance)) return;

            RivalWeapons.GiveMelee(pawn, BluntPower);
            RivalWeapons.TrainMelee(pawn);
        }

        public override bool IsRival(Pawn pawn)
        {
            return pawn.GetComp<CompHaki>() is CompHaki haki && haki.IsRival && haki.IsConqueror;
        }

        public override string Describe(Pawn pawn)
        {
            var haki = pawn.GetComp<CompHaki>();
            return $"{pawn.LabelShortCap} has Conqueror's Haki, and their will alone can make the weak faint. They are {haki.RivalStyle}. Combined Haki level: {haki.ConquerorLevel}.";
        }

        private static float BluntPower(ThingDef weapon)
        {
            var tool = SignatureMoveInfo.StrongestTool(weapon);
            return SignatureMoveInfo.IsBlunt(tool) ? tool.power : 0f;
        }
    }
}

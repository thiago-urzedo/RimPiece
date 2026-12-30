using RimPiece.Core.Abilities;
using RimPiece.Core.Effects;
using RimPiece.Haki.Components;
using RimPiece.Haki.Effects;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Abilities
{
    public class CompPropertiesRaimeiHakke : CompProperties_AbilityEffect
    {
        public CompPropertiesRaimeiHakke()
        {
            compClass = typeof(CompAbilityRaimeiHakke);
        }
    }

    public class CompAbilityRaimeiHakke : CompAbilityHaki, ICompAbilityEffectOnJumpCompleted
    {
        private const float Reach = 2.9f;

        private static readonly SignatureMoveInfo Move = SignatureMoveInfo.Of(SignatureMove.RaimeiHakke);

        protected override float CostFraction => CompHaki.RaimeiCostFraction;

        protected override string WhyNot()
        {
            return Move.FitsWeaponOf(User) ? base.WhyNot() : "Needs a blunt melee weapon, like a mace or a club";
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            return VerbLeap.CanLand(User, target, throwMessages) && base.Valid(target, throwMessages);
        }

        public void OnJumpCompleted(IntVec3 origin, LocalTargetInfo target)
        {
            var victim = target.Pawn;
            if (!Move.FitsWeaponOf(User) || victim == null || victim.Dead || !victim.Spawned || victim.Map != User.Map
                || victim.Position.DistanceTo(User.Position) > Reach)
            {
                RaimeiHakkeFlash.Spawn(origin.ToVector3Shifted(), User.DrawPos, User.Map, hit: false);
                return;
            }

            User.rotationTracker.FaceTarget(victim);
            Haki.StrikeRaimeiHakke(victim, origin);
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Casting || !User.Spawned || !User.IsHashIntervalTick(5)) return;

            var spot = User.DrawPos + Gen.RandomHorizontalVector(0.7f);
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, User.Map, Rand.Range(0.6f, 1.1f), rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, User.DrawPos, User.Map, 1.6f, color: new Color(1f, 0.12f, 0.1f, 0.3f));
        }

        public override string ExtraTooltipPart()
        {
            return Move.FitsWeaponOf(User) ? $"{base.ExtraTooltipPart()}\nDamage: {Haki.GetRaimeiDamage():F0}" : base.ExtraTooltipPart();
        }
    }
}

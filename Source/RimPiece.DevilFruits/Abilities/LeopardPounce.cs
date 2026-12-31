using RimPiece.Core.Powers;
using RimPiece.Core.Abilities;
using RimPiece.DevilFruits.Zoan;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    public class CompPropertiesAbilityPounce : CompPropertiesAbilityFruit
    {
        public float damage;
        public float armorPenetration;
        public int stunTicks;
    }

    public class CompAbilityPounce : CompAbilityFruit, ICompAbilityEffectOnJumpCompleted
    {
        private const float Reach = 2.9f;
        private const float DamagePerLevel = 0.03f;
        private const float LeastDistanceForEnemy = 3f;

        private CompPropertiesAbilityPounce PounceProps => (CompPropertiesAbilityPounce)props;

        protected override string WhyNot()
        {
            return base.WhyNot() ?? (ZoanForms.Of(User) == null ? "Not possible in human form" : null);
        }

        public override float WorthForEnemy(Pawn foe)
        {
            return foe.Position.InHorDistOf(User.Position, LeastDistanceForEnemy) || !VerbLeap.CanLand(User, foe, throwMessages: false) ? 0f : Damage();
        }

        protected override float Use(LocalTargetInfo target)
        {
            Fruit.Stamina.TrySpend(Cost);
            return 0f;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            return VerbLeap.CanLand(User, target, throwMessages) && base.Valid(target, throwMessages);
        }

        public void OnJumpCompleted(IntVec3 origin, LocalTargetInfo target)
        {
            var victim = target.Pawn;
            if (victim == null || victim.Dead || !victim.Spawned || victim.Map != User.Map
                || victim.Position.DistanceTo(User.Position) > Reach) return;

            User.rotationTracker.FaceTarget(victim);
            HakiHits.StrikeInMelee(User, victim, new DamageInfo(FruitDefOf.RimPieceMaul, Damage(), PounceProps.armorPenetration,
                (victim.Position - User.Position).AngleFlat, User));
            if (!victim.Dead) victim.stances?.stunner?.StunFor(PounceProps.stunTicks, User);
        }

        private float Damage()
        {
            var level = Fruit?.Level ?? 0;
            return Mathf.Round(PounceProps.damage * (1f + level * DamagePerLevel) * User.GetStatValue(StatDefOf.MeleeDamageFactor));
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nDamage: {Damage():F0}";
        }
    }

    public class VerbPounce : VerbLeap
    {
    }
}

using System.Linq;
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

    /// <summary>Pays for the leap, and strikes the target when the user lands next to it.</summary>
    public class CompAbilityPounce : CompAbilityFruit, ICompAbilityEffectOnJumpCompleted
    {
        private const float Reach = 2.9f;
        private const float DamagePerLevel = 0.03f;

        private CompPropertiesAbilityPounce PounceProps => (CompPropertiesAbilityPounce)props;

        protected override string WhyNot()
        {
            return base.WhyNot() ?? (ZoanForms.Of(User) == null ? "Not possible in human form" : null);
        }

        // The hit gives the XP
        protected override float Use(LocalTargetInfo target)
        {
            Fruit.Stamina.TrySpend(Cost);
            return 0f;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            if (target.Pawn != null && LandingCell(User, target.Pawn).IsValid) return base.Valid(target, throwMessages);

            if (throwMessages) Messages.Message("No room to land there", User, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        /// <summary>The free tile next to the target that is closest to the user.</summary>
        public static IntVec3 LandingCell(Pawn user, Pawn target)
        {
            var map = user.Map;
            var cells = GenAdj.CellsAdjacent8Way(target).Where(cell => JumpUtility.ValidJumpTarget(user, map, cell)
                && (cell == user.Position || cell.GetFirstPawn(map) == null)
                && GenSight.LineOfSight(user.Position, cell, map, skipFirstCell: true)).ToList();
            return cells.Count == 0 ? IntVec3.Invalid : cells.MinBy(cell => cell.DistanceToSquared(user.Position));
        }

        public void OnJumpCompleted(IntVec3 origin, LocalTargetInfo target)
        {
            var victim = target.Pawn;
            if (victim == null || victim.Dead || !victim.Spawned || victim.Map != User.Map
                || victim.Position.DistanceTo(User.Position) > Reach) return;

            User.rotationTracker.FaceTarget(victim);
            victim.TakeDamage(new DamageInfo(FruitDefOf.RimPieceMaul, Damage(), PounceProps.armorPenetration,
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

    /// <summary>Casts the ability, then sends the user flying to a tile next to the target.</summary>
    public class VerbPounce : Verb_CastAbility
    {
        protected override bool TryCastShot()
        {
            var target = currentTarget.Pawn;
            if (target == null || !target.Spawned || !ability.CanCast.Accepted) return false;

            var landing = CompAbilityPounce.LandingCell(CasterPawn, target);
            if (!landing.IsValid || !base.TryCastShot()) return false;
            return JumpUtility.DoJump(CasterPawn, landing, null, verbProps, ability, target);
        }
    }
}

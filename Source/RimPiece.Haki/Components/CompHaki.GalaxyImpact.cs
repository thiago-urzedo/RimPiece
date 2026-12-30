using RimPiece.Haki.Effects;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        public const float GalaxyCostFraction = 0.5f;

        private const float GalaxyDamage = 47f;
        private const float GalaxyDamagePerLevel = 2f;
        private const float GalaxyDamagePerMelee = 1f;
        private const float GalaxyEdgeFactor = 0.35f;
        private const float GalaxyRadius = 7f;
        private const float GalaxyMaxRadius = 9f;
        private const float GalaxyBuildingFactor = 10f;
        private const int GalaxyPush = 4;
        private const int GalaxyStunTicks = 90;

        private int LevelsAboveGalaxy => Mathf.Max(0, ConquerorLevel - SignatureMoveInfo.Of(SignatureMove.GalaxyImpact).Level);

        public float GetGalaxyRadius()
        {
            return Mathf.Lerp(GalaxyRadius, GalaxyMaxRadius, LevelsAboveGalaxy / 6f);
        }

        public float GetGalaxyDamage()
        {
            var user = (Pawn)parent;
            var melee = user.skills?.GetSkill(SkillDefOf.Melee).Level ?? 0;
            return (GalaxyDamage + GalaxyDamagePerLevel * LevelsAboveGalaxy + GalaxyDamagePerMelee * melee)
                   * user.GetStatValue(StatDefOf.MeleeDamageFactor);
        }

        public void ReleaseGalaxyImpact()
        {
            var user = (Pawn)parent;
            GalaxyImpactBlast.Spawn(user, GetGalaxyRadius());
        }

        public void HitWithGalaxyImpact(Thing target, IntVec3 center, float distance, float radius)
        {
            var user = (Pawn)parent;
            var share = Mathf.Clamp01(distance / radius);
            var damage = GetGalaxyDamage() * Mathf.Lerp(1f, GalaxyEdgeFactor, share);
            var away = target.Position - center;
            if (away == IntVec3.Zero) away = GenAdj.AdjacentCells.RandomElement();

            if (target is Pawn victim)
            {
                GainArmamentXpFrom(victim, damage * 0.1f);
                damage = Withstand(user, victim, damage, out var rival, out _);
                damage += ThrowBack(user, victim, away, rival ? 1 : Mathf.RoundToInt(Mathf.Lerp(GalaxyPush, 1f, share)));
                HitWithSignature(user, victim, damage, away.AngleFlat, null);
                if (!victim.Dead) victim.stances?.stunner?.StunFor(GalaxyStunTicks, user);
                return;
            }

            target.TakeDamage(new DamageInfo(DamageDefOf.Blunt, damage * GalaxyBuildingFactor, SignaturePenetration, away.AngleFlat, user,
                instigatorGuilty: !user.Drafted));
        }
    }
}

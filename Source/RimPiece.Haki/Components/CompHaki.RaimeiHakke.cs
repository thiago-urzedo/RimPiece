using RimPiece.Haki.Effects;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        public const float RaimeiCostFraction = 0.4f;

        private const float RaimeiDamageFactor = 2.9f;
        private const float RaimeiFactorPerLevel = 0.05f;
        private const int RaimeiPush = 5;
        private const int RaimeiClashPush = 2;
        private const int RaimeiStunTicks = 150;

        public float GetRaimeiDamage()
        {
            var user = (Pawn)parent;
            var weapon = user.equipment?.Primary;
            var tool = weapon == null ? null : SignatureMoveInfo.StrongestTool(weapon);
            if (tool == null) return 0f;

            return tool.AdjustedBaseMeleeDamageAmount(weapon, DamageDefOf.Blunt) * user.GetStatValue(StatDefOf.MeleeDamageFactor)
                   * (RaimeiDamageFactor + RaimeiFactorPerLevel * Mathf.Max(0, ConquerorLevel - InfusionLevel));
        }

        public void StrikeRaimeiHakke(Pawn victim, IntVec3 origin)
        {
            var user = (Pawn)parent;
            var damage = GetRaimeiDamage();
            var center = victim.DrawPos;

            RaimeiHakkeFlash.Spawn(origin.ToVector3Shifted(), center, user.Map, hit: true);
            GainArmamentXpFrom(victim, damage * 0.2f);
            damage = Withstand(user, victim, damage, out var rival, out var foreseen);

            var charge = victim.Position - (origin.AdjacentTo8WayOrInside(victim.Position) ? user.Position : origin);
            damage += ThrowBack(user, victim, charge, rival ? RaimeiClashPush : RaimeiPush);
            HitWithSignature(user, victim, damage, charge.AngleFlat, user.equipment.Primary.def);
            if (victim.Dead || victim.Downed) return;

            victim.stances?.stunner?.StunFor(RaimeiStunTicks, user);
            if (!foreseen && CanFaint(victim) && victim.RaceProps.IsFlesh && Rand.Chance(FaintChance(user, ConquerorLevel - WillOf(victim)))) Faint(victim);
        }
    }
}

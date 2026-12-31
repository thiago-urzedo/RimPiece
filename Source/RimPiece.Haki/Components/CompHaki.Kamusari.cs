using System.Collections.Generic;
using System.Linq;
using RimPiece.Haki.Effects;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        public const float KamusariCostFraction = 0.5f;
        public const float KamusariReach = 5.5f;
        public const float KamusariHalfAngle = 92f;
        public const float KamusariFaintRadius = 9f;

        private const float KamusariDamageFactor = 3.2f;
        private const float KamusariFactorPerLevel = 0.1f;
        private const float KamusariPenetration = 0.8f;
        private const float KamusariBuildingFactor = 5f;
        private const int KamusariPush = 4;
        private const int KamusariClashPush = 1;
        private const int KamusariStunTicks = 90;

        public float GetKamusariDamage()
        {
            var user = (Pawn)parent;
            var weapon = user.equipment?.Primary;
            var tool = weapon == null ? null : SignatureMoveInfo.StrongestCut(weapon);
            if (tool == null) return 0f;

            var levels = Mathf.Max(0, ConquerorLevel - SignatureMoveInfo.Of(SignatureMove.Kamusari).Level);
            return tool.AdjustedBaseMeleeDamageAmount(weapon, DamageDefOf.Cut) * user.GetStatValue(StatDefOf.MeleeDamageFactor)
                   * (KamusariDamageFactor + KamusariFactorPerLevel * levels);
        }

        public static IEnumerable<IntVec3> KamusariArc(IntVec3 from, float angle, Map map)
        {
            return GenRadial.RadialCellsAround(from, KamusariReach, false)
                .Where(cell => cell.InBounds(map) && Mathf.Abs(TurnTo(from, cell, angle)) <= KamusariHalfAngle);
        }

        public static float TurnTo(IntVec3 from, IntVec3 cell, float angle)
        {
            return Mathf.DeltaAngle(angle, (cell - from).AngleFlat);
        }

        public void ReleaseKamusari(LocalTargetInfo target)
        {
            var user = (Pawn)parent;
            KamusariSlash.Spawn(user, (target.Cell - user.Position).AngleFlat, GetKamusariDamage(), user.equipment.Primary.def);
        }

        public bool CutWithKamusari(Pawn victim, float damage, IntVec3 away, ThingDef weapon)
        {
            var user = (Pawn)parent;
            GainArmamentXpFrom(victim, damage * 0.1f);
            damage = Withstand(user, victim, damage, out var rival, out var foreseen);
            if (foreseen) return false;

            damage += ThrowBack(user, victim, away, rival ? KamusariClashPush : KamusariPush);
            HitWithSignature(user, victim, damage, away.AngleFlat, weapon, DamageDefOf.Cut, KamusariPenetration);
            if (!victim.Dead) victim.stances?.stunner?.StunFor(KamusariStunTicks, user);
            return true;
        }

        public void CutWithKamusari(Building building, float damage, IntVec3 away)
        {
            building.TakeDamage(new DamageInfo(DamageDefOf.Cut, damage * KamusariBuildingFactor, KamusariPenetration, away.AngleFlat, parent));
        }

        public void PressWithKamusari(Pawn victim)
        {
            if (victim.Downed || !victim.RaceProps.IsFlesh) return;

            var user = (Pawn)parent;
            var gap = ConquerorLevel - WillOf(victim);
            if (IsFriend(user, victim)) PressFriend(user, victim, gap, controlled: true);
            else if (victim.GetComp<CompHaki>()?.IsConqueror != true) PressEnemy(user, victim, gap);
        }
    }
}

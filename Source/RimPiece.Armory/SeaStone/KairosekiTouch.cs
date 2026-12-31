using RimPiece.Core.Powers;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Armory.SeaStone
{
    public static class KairosekiTouch
    {
        public const float HandcuffedHakiFactor = 0.5f;

        public static bool IsMadeOf(DamageInfo dinfo)
        {
            var weapon = (dinfo.Instigator as Pawn)?.equipment?.Primary;
            if (weapon == null || dinfo.Def == null || dinfo.Weapon != weapon.def) return false;

            return dinfo.Def.isRanged
                ? weapon.GetComp<CompKairosekiRounds>()?.Loaded == true
                : weapon.Stuff == ArmoryDefOf.RimPieceKairoseki;
        }

        public static float GripOn(Pawn pawn)
        {
            if (pawn?.health == null || !Kairoseki.IsFruitUser(pawn)) return 0f;
            if (Handcuffs.On(pawn) != null || pawn.equipment?.Primary?.Stuff == ArmoryDefOf.RimPieceKairoseki) return 1f;

            var touch = pawn.health.hediffSet.GetFirstHediffOfDef(ArmoryDefOf.RimPieceKairosekiTouch) as HediffKairosekiTouch;
            return touch == null ? 0f : Mathf.Clamp01((float)touch.Hits / HediffKairosekiTouch.HitsToShutOff);
        }

        public static float HakiFactor(Pawn pawn)
        {
            return Handcuffs.On(pawn) != null && Kairoseki.IsFruitUser(pawn) ? HandcuffedHakiFactor : 1f;
        }

        public static void OnHit(Pawn victim, DamageInfo dinfo, DamageWorker.DamageResult result)
        {
            if (victim.Dead || result == null || result.totalDamageDealt <= 0f || !IsMadeOf(dinfo) || !Kairoseki.IsFruitUser(victim)) return;

            var touch = victim.health.hediffSet.GetFirstHediffOfDef(ArmoryDefOf.RimPieceKairosekiTouch) as HediffKairosekiTouch
                        ?? (HediffKairosekiTouch)victim.health.AddHediff(ArmoryDefOf.RimPieceKairosekiTouch);
            touch.Add(dinfo.Instigator, dinfo.Def.isRanged ? result.LastHitPart : null);
        }
    }
}

using HarmonyLib;
using Verse;
using RimWorld;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    /// <summary>
    /// Applies Armament Haki and Conqueror's Infusion to a hit. It has to happen here, at the start of TakeDamage:
    /// later steps only get a copy of the hit, so changing it there does nothing.
    /// </summary>
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class PatchDamage
    {
        public static void Prefix(Thing __instance, ref DamageInfo dinfo)
        {
            if (dinfo.Def == null || !dinfo.Def.harmsHealth || dinfo.Amount <= 0f || __instance.Destroyed) return;

            var victim = __instance as Pawn;
            var attacker = dinfo.Instigator as Pawn;
            if (attacker == __instance) attacker = null;
            if (victim == null && attacker == null) return;

            // Surgery and executions are not attacks
            if (dinfo.Def == DamageDefOf.SurgicalCut || dinfo.Def.execution) return;
            if (victim != null && (victim.Dead || !dinfo.Def.ExternalViolenceFor(victim))) return;

            var victimHaki = victim?.GetComp<CompHaki>();
            var attackerHaki = attacker?.GetComp<CompHaki>();
            var threat = dinfo.Amount;

            var kind = KindOf(dinfo, attacker, __instance);
            var empowered = kind != HitKind.Other && attackerHaki != null && (attackerHaki.IsHardened || attackerHaki.IsInfused);
            if (empowered) attackerHaki.EmpowerHit(ref dinfo, kind, PatchMeleeStrike.IsRyuo, victim, victimHaki);

            if (victimHaki == null || !victimHaki.IsHakiUser) return;

            victimHaki.GuardHit(ref dinfo, empowered ? attackerHaki : null);
            if (victimHaki.Awareness > 0f) victimHaki.GainXpFromThreat(threat * 0.32f, dinfo.Instigator);
        }

        public static HitKind KindOf(DamageInfo dinfo, Pawn attacker, Thing victim)
        {
            if (attacker == null) return HitKind.Other;
            if (PatchMeleeStrike.IsStriking(attacker, victim)) return HitKind.Melee;

            var weapon = dinfo.Weapon;
            if (weapon == null || !weapon.IsRangedWeapon || !dinfo.Def.isRanged || dinfo.Def.isExplosive) return HitKind.Other;
            return weapon.techLevel <= TechLevel.Medieval ? HitKind.Thrown : HitKind.Gun;
        }
    }
}

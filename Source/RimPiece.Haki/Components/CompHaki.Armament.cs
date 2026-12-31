using HarmonyLib;
using RimWorld;
using System.Linq;
using RimPiece.Core.Abilities;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    public enum HitKind
    {
        Other,
        Melee,
        Thrown,
        Gun
    }

    public partial class CompHaki
    {
        public const int EmissionLevel = 10;
        public const int RyuoLevel = 14;
        public const int InternalDestructionLevel = 18;

        private const float GunBonusFactor = 0.25f;
        private const float EmissionCost = 4f;
        private const float RyuoCost = 5f;
        private const float InternalDamageFactor = 0.4f;
        private const int PushStunTicks = 60;

        private const float ClashLossPerLevel = 0.1f;

        private const int CalmDownTicks = 600;
        private const float HardenMinStamina = 20f;
        private const float ReleaseStamina = 5f;
        private const float HardenRange = 15f;

        private static readonly AccessTools.StructFieldRef<DamageInfo, float> ArmorPenetration =
            AccessTools.StructFieldRefAccess<DamageInfo, float>("armorPenetrationInt");

        private int _lastDangerTick = -999999;

        public bool IsHardened =>
            parent is Pawn p && p.health.hediffSet.HasHediff(HakiDefOf.RimPieceArmamentHaki) && IsHakiUser;

        public float GetGuardReduction()
        {
            return (0.05f + ArmamentLevel * 0.005f) * Awareness;
        }

        public float GetHardeningReduction()
        {
            return (0.10f + ArmamentLevel * 0.01f) * Restraint;
        }

        public float GetArmorBonus()
        {
            return ArmamentLevel * 0.03f * Restraint;
        }

        public float GetDamageBonus()
        {
            return (0.10f + ArmamentLevel * 0.025f) * Restraint;
        }

        public float GetUnarmedBonusDamage()
        {
            return ArmamentLevel * 0.3f * Restraint;
        }

        public float GetPenetrationBonus()
        {
            return (0.10f + ArmamentLevel * 0.02f) * Restraint;
        }

        public float GetEmissionChance()
        {
            return ArmamentLevel < EmissionLevel ? 0f : (0.15f + (ArmamentLevel - EmissionLevel) * 0.015f) * Restraint;
        }

        public int GetEmissionDistance()
        {
            return 1 + (ArmamentLevel - EmissionLevel) / 5;
        }

        public float GetRyuoChance()
        {
            return ArmamentLevel < RyuoLevel ? 0f : (0.20f + (ArmamentLevel - RyuoLevel) * 0.025f) * Restraint;
        }

        public static bool KnowsRyuo(Pawn pawn)
        {
            var haki = pawn?.GetComp<CompHaki>();
            return haki != null && haki.IsHakiUser && haki.ArmamentLevel >= RyuoLevel;
        }

        public static bool HasStaminaFor(Pawn pawn, float share)
        {
            var stamina = pawn.GetComp<CompHaki>()?.Stamina;
            return stamina != null && stamina.Current >= stamina.Max * share && !pawn.health.hediffSet.HasHediff(HakiDefOf.RimPieceHakiExhaustion);
        }

        public static bool SpendStaminaShare(Pawn pawn, float share)
        {
            var stamina = pawn.GetComp<CompHaki>()?.Stamina;
            return stamina != null && stamina.TrySpend(stamina.Max * share);
        }

        public float GetClashStrength(CompHaki other)
        {
            if (other == null || !other.IsHardened) return 1f;
            return Mathf.Clamp01(1f - (other.ArmamentLevel - ArmamentLevel) * ClashLossPerLevel);
        }

        public void EmpowerHit(ref DamageInfo dinfo, HitKind kind, bool ryuo, Pawn victim, CompHaki victimHaki)
        {
            var amount = dinfo.Amount;
            var penetration = dinfo.ArmorPenetrationInt;
            var share = kind == HitKind.Gun ? GunBonusFactor : 1f;

            if (IsHardened)
            {
                GainArmamentXpFrom(victim, dinfo.Amount * (kind == HitKind.Melee ? 0.48f : 0.4f));

                var strength = GetClashStrength(victimHaki) * share;
                amount *= 1f + GetDamageBonus() * strength;
                penetration += GetPenetrationBonus() * strength;

                var unarmed = dinfo.Weapon == null || !dinfo.Weapon.IsWeapon;
                if (kind == HitKind.Melee && unarmed) amount += GetUnarmedBonusDamage() * strength;

                if (victimHaki != null && victimHaki.IsHardened)
                {
                    penetration += victimHaki.GetArmorBonus() * (1f - victimHaki.GetClashStrength(this));
                }
            }

            if (IsInfused)
            {
                amount *= 1f + InfusionDamageBonus * share;
                penetration += InfusionPenetration * share;
                if (victim != null && Rand.Chance(InfusionStunChance)) victim.stances?.stunner?.StunFor(30, parent);
            }

            dinfo.SetAmount(amount);
            ArmorPenetration(ref dinfo) = penetration;
            if (ryuo) dinfo.SetIgnoreArmor(true);
        }

        public void GuardHit(ref DamageInfo dinfo, CompHaki attackerHaki)
        {
            var hardened = IsHardened;
            GainArmamentXpFrom(dinfo.Instigator, dinfo.Amount * (hardened ? 0.8f : 0.2f));

            var factor = 1f - GetGuardReduction();
            if (hardened) factor *= 1f - GetHardeningReduction() * GetClashStrength(attackerHaki);
            dinfo.SetAmount(dinfo.Amount * factor);
        }

        public bool TryRyuo(CompHaki victimHaki)
        {
            return Rand.Chance(GetRyuoChance() * GetClashStrength(victimHaki)) && TrySpendStamina(RyuoCost);
        }

        public void AfterStrike(Pawn victim, float damageDealt, bool ryuo)
        {
            if (ryuo)
            {
                ThrowArmamentText(victim, "Ryuo!");
                if (ArmamentLevel >= InternalDestructionLevel && !victim.Dead) DestroyFromWithin(victim, damageDealt);
            }

            if (victim.Dead || victim.Downed || !victim.Spawned) return;

            var chance = GetEmissionChance() * GetClashStrength(victim.GetComp<CompHaki>());
            if (Rand.Chance(chance)) TryPush(victim);
        }

        private void DestroyFromWithin(Pawn victim, float damageDealt)
        {
            var hediffSet = victim.health.hediffSet;
            var core = victim.RaceProps.body.corePart;
            var organs = hediffSet.GetNotMissingParts(depth: BodyPartDepth.Inside)
                .Where(part => part.parent == core && !part.def.IsSolid(part, hediffSet.hediffs));
            if (!organs.TryRandomElement(out var organ)) return;

            var dinfo = new DamageInfo(DamageDefOf.Blunt, Mathf.Max(2f, damageDealt * InternalDamageFactor), 0f, -1f, parent, organ);
            dinfo.SetIgnoreArmor(true);
            dinfo.SetAllowDamagePropagation(false);
            HakiStrike.Deal(victim, dinfo);
        }

        private void TryPush(Pawn victim)
        {
            var attacker = (Pawn)parent;
            if (!attacker.Spawned || attacker.Map != victim.Map || victim.BodySize > attacker.BodySize * 2f) return;

            var offset = victim.Position - attacker.Position;
            var step = new IntVec3(Mathf.Clamp(offset.x, -1, 1), 0, Mathf.Clamp(offset.z, -1, 1));
            if (step == IntVec3.Zero || !TrySpendStamina(EmissionCost)) return;

            Push(victim, step, GetEmissionDistance());
            victim.stances?.stunner?.StunFor(PushStunTicks, attacker, addBattleLog: false);
            FleckMaker.ThrowDustPuff(victim.DrawPos, victim.Map, 1.2f);
            ThrowArmamentText(victim, "Emission!");
        }

        private static int Push(Pawn victim, IntVec3 step, int distance)
        {
            var destination = victim.Position;
            var pushed = 0;
            while (pushed < distance && CanBePushedTo(destination, step, victim.Map))
            {
                destination += step;
                pushed++;
            }

            if (pushed == 0) return 0;

            victim.Position = destination;
            victim.Notify_Teleported(endCurrentJob: true, resetTweenedPos: false);
            return pushed;
        }

        private static bool CanBePushedTo(IntVec3 from, IntVec3 step, Map map)
        {
            var cell = from + step;
            if (!cell.InBounds(map) || !cell.Standable(map) || cell.GetDoor(map) != null || cell.GetFirstPawn(map) != null) return false;

            return new IntVec3(from.x + step.x, 0, from.z).Walkable(map) && new IntVec3(from.x, 0, from.z + step.z).Walkable(map);
        }

        private void GainArmamentXpFrom(Thing enemy, float amount)
        {
            if (!IsHakiUser || enemy == null || !parent.HostileTo(enemy)) return;
            if (enemy is Pawn pawn)
            {
                if (pawn.Downed) return;
                amount *= Mathf.Clamp(pawn.kindDef.combatPower / 60f, 0.5f, 1.5f);
                var haki = pawn.GetComp<CompHaki>();
                if (haki != null && haki.IsHakiUser) amount *= 1f + haki.ArmamentLevel * 0.05f;
            }

            GainArmamentXp(amount);
        }

        private void UpdateEnemyPowers(Pawn p)
        {
            if (p.Faction != null && p.Faction.IsPlayer) return;

            if (InFight(p)) _lastDangerTick = Find.TickManager.TicksGame;

            // First, because the toggles would otherwise eat up its cost
            if (IsConqueror)
            {
                UseEnemyPressure(p);
                UseEnemySignature(p);
            }

            UpdateEnemyToggle(p, HakiDefOf.RimPieceArmamentToggle, HardenMinStamina, ReleaseStamina);
            if (IsConqueror)
            {
                UpdateEnemyToggle(p, HakiDefOf.RimPieceInfusionToggle, Stamina.Max * 0.2f, Stamina.Max * 0.1f);
            }
        }

        private void UseEnemyPressure(Pawn p)
        {
            if (_lastDangerTick != Find.TickManager.TicksGame || p.InMentalState) return;

            var pressure = p.abilities.GetAbility(HakiDefOf.RimPieceConquerorBlast);
            if (pressure != null && pressure.CanCast.Accepted && PressureIsWorthIt(p)) pressure.Activate(p, p);
        }

        private void UpdateEnemyToggle(Pawn p, AbilityDef def, float startAbove, float stopBelow)
        {
            if (!(p.abilities.GetAbility(def) is AbilityToggle toggle)) return;

            var now = Find.TickManager.TicksGame;
            if (toggle.Active)
            {
                if (p.Downed || Stamina.Current <= stopBelow || now - _lastDangerTick > CalmDownTicks) toggle.TurnOff();
            }
            else if (now == _lastDangerTick && Stamina.Current >= startAbove && !p.InMentalState)
            {
                toggle.TurnOn();
            }
        }

        private bool InFight(Pawn p)
        {
            if (p.Downed) return false;
            if (Find.TickManager.TicksGame - _lastEnemyHitTick < 60) return true;

            var aimedAt = p.TargetCurrentlyAimingAt.Thing;
            if (aimedAt != null && aimedAt.HostileTo(p)) return true;

            var target = p.mindState?.enemyTarget;
            return target != null && target.Spawned && target.Map == p.Map && target.HostileTo(p)
                   && target.Position.InHorDistOf(p.Position, HardenRange);
        }

        private static void ThrowArmamentText(Thing thing, string text)
        {
            if (thing.Spawned) MoteMaker.ThrowText(thing.DrawPos, thing.Map, text, new Color(0.75f, 0.6f, 1f));
        }

        public string ArmamentSummary()
        {
            var guard = GetGuardReduction();
            var text = guard <= 0f ? "Guard: off (downed or exhausted)" : $"Guard: {guard:P0} less damage taken, always on";

            text += "\n\nWhile hardened:";
            text += $"\nMelee, bows and thrown weapons: +{GetDamageBonus():P0} damage, +{GetPenetrationBonus():P0} armor penetration";
            text += $"\nGuns: +{GetDamageBonus() * GunBonusFactor:P0} damage, +{GetPenetrationBonus() * GunBonusFactor:P0} armor penetration";
            text += $"\nUnarmed: +{GetUnarmedBonusDamage():F1} extra damage";
            text += $"\nArmor: +{GetArmorBonus():P0}";
            text += $"\nDamage taken: a further {GetHardeningReduction():P0} less";
            text += ArmamentUnlock(EmissionLevel,
                $"Emission: {GetEmissionChance():P0} to knock enemies back {GetEmissionDistance()} tiles in melee", "Emission");
            text += ArmamentUnlock(RyuoLevel, $"Ryuo: {GetRyuoChance():P0} to ignore armor in melee", "Ryuo");
            text += ArmamentUnlock(InternalDestructionLevel, "Internal destruction: Ryuo also damages an organ", "Internal destruction");
            return text + "\n\nWhen two hardened users clash, the weaker one loses 10% of their bonuses per level of difference.";
        }

        private string ArmamentUnlock(int level, string unlocked, string locked)
        {
            return "\n" + (ArmamentLevel >= level ? unlocked : $"{locked}: level {level}");
        }
    }
}

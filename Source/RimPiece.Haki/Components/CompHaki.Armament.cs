using HarmonyLib;
using RimWorld;
using System.Linq;
using TaranMagicFramework;
using UnityEngine;
using Verse;
using AbilityDef = TaranMagicFramework.AbilityDef;

namespace RimPiece.Haki.Components
{
    public enum HitKind
    {
        // Explosions, fire and anything else Haki can't be put into
        Other,
        Melee,
        // Bows and thrown weapons, which carry Haki as well as a fist does
        Thrown,
        Gun
    }

    // Armament Haki. A weak guard is always on and free; the Hardening toggle adds the real power, for stamina.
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

        // Each level of difference in a clash costs the weaker side this much of its bonus
        private const float ClashLossPerLevel = 0.1f;

        // Enemies stop hardening this long after the fight, or when this low on stamina, so they don't exhaust themselves
        private const int CalmDownTicks = 600;
        private const float HardenMinStamina = 20f;
        private const float ReleaseStamina = 5f;
        private const float HardenRange = 15f;

        private static readonly AccessTools.StructFieldRef<DamageInfo, float> ArmorPenetration =
            AccessTools.StructFieldRefAccess<DamageInfo, float>("armorPenetrationInt");

        private int _lastDangerTick = -999999;

        public bool IsHardened =>
            parent is Pawn p && p.health.hediffSet.HasHediff(HakiDefOf.RimPieceArmamentHaki) && IsHakiUser;

        /// <summary>Share of damage the always-on guard stops.</summary>
        public float GetGuardReduction()
        {
            return (0.05f + _armamentLevel * 0.005f) * Awareness;
        }

        /// <summary>Share of the remaining damage that Hardening stops, on top of its armor.</summary>
        public float GetHardeningReduction()
        {
            return 0.10f + _armamentLevel * 0.01f;
        }

        public float GetArmorBonus()
        {
            return _armamentLevel * 0.03f;
        }

        public float GetDamageBonus()
        {
            return 0.10f + _armamentLevel * 0.025f;
        }

        public float GetUnarmedBonusDamage()
        {
            return _armamentLevel * 0.3f;
        }

        public float GetPenetrationBonus()
        {
            return 0.10f + _armamentLevel * 0.02f;
        }

        public float GetEmissionChance()
        {
            return _armamentLevel < EmissionLevel ? 0f : 0.15f + (_armamentLevel - EmissionLevel) * 0.015f;
        }

        public int GetEmissionDistance()
        {
            return 1 + (_armamentLevel - EmissionLevel) / 5;
        }

        public float GetRyuoChance()
        {
            return _armamentLevel < RyuoLevel ? 0f : 0.20f + (_armamentLevel - RyuoLevel) * 0.025f;
        }

        /// <summary>How much of this pawn's Hardening holds against the other's: 1 unless the other is hardened and stronger.</summary>
        public float GetClashStrength(CompHaki other)
        {
            if (other == null || !other.IsHardened) return 1f;
            return Mathf.Clamp01(1f - (other._armamentLevel - _armamentLevel) * ClashLossPerLevel);
        }

        /// <summary>Strengthens a hit this hardened or infused pawn is dealing.</summary>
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

                // A stronger user's hit also breaks through the armor that Hardening gives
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

        /// <summary>Weakens a hit this pawn is taking.</summary>
        public void GuardHit(ref DamageInfo dinfo, CompHaki attackerHaki)
        {
            var hardened = IsHardened;
            GainArmamentXpFrom(dinfo.Instigator, dinfo.Amount * (hardened ? 0.8f : 0.2f));

            var factor = 1f - GetGuardReduction();
            if (hardened) factor *= 1f - GetHardeningReduction() * GetClashStrength(attackerHaki);
            dinfo.SetAmount(dinfo.Amount * factor);
        }

        /// <summary>Rolled once per melee strike that lands, before its damage.</summary>
        public bool TryRyuo(CompHaki victimHaki)
        {
            return Rand.Chance(GetRyuoChance() * GetClashStrength(victimHaki)) && TrySpendStamina(RyuoCost);
        }

        /// <summary>What follows a hardened melee strike that landed.</summary>
        public void AfterStrike(Pawn victim, float damageDealt, bool ryuo)
        {
            if (ryuo)
            {
                ThrowArmamentText(victim, "Ryuo!");
                if (_armamentLevel >= InternalDestructionLevel && !victim.Dead) DestroyFromWithin(victim, damageDealt);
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
            victim.TakeDamage(dinfo);
        }

        private void TryPush(Pawn victim)
        {
            var attacker = (Pawn)parent;
            if (!attacker.Spawned || attacker.Map != victim.Map || victim.BodySize > attacker.BodySize * 2f) return;

            var offset = victim.Position - attacker.Position;
            var step = new IntVec3(Mathf.Clamp(offset.x, -1, 1), 0, Mathf.Clamp(offset.z, -1, 1));
            if (step == IntVec3.Zero || !TrySpendStamina(EmissionCost)) return;

            var destination = victim.Position;
            for (var i = 0; i < GetEmissionDistance(); i++)
            {
                if (!CanBePushedTo(destination, step, victim.Map)) break;
                destination += step;
            }

            if (destination != victim.Position)
            {
                victim.Position = destination;
                // Keeping the drawn position makes them slide there instead of jumping
                victim.Notify_Teleported(endCurrentJob: true, resetTweenedPos: false);
            }

            victim.stances?.stunner?.StunFor(PushStunTicks, attacker, addBattleLog: false);
            FleckMaker.ThrowDustPuff(victim.DrawPos, victim.Map, 1.2f);
            ThrowArmamentText(victim, "Emission!");
        }

        private static bool CanBePushedTo(IntVec3 from, IntVec3 step, Map map)
        {
            var cell = from + step;
            if (!cell.InBounds(map) || !cell.Standable(map) || cell.GetDoor(map) != null || cell.GetFirstPawn(map) != null) return false;

            // Not through the corner between two walls
            return new IntVec3(from.x + step.x, 0, from.z).Walkable(map) && new IntVec3(from.x, 0, from.z + step.z).Walkable(map);
        }

        /// <summary>Only real enemies teach anything, and stronger ones teach more.</summary>
        private void GainArmamentXpFrom(Thing enemy, float amount)
        {
            if (!IsHakiUser || enemy == null || !parent.HostileTo(enemy)) return;
            if (enemy is Pawn pawn)
            {
                if (pawn.Downed) return;
                amount *= Mathf.Clamp(pawn.kindDef.combatPower / 60f, 0.5f, 1.5f);
                var haki = pawn.GetComp<CompHaki>();
                if (haki != null && haki.IsHakiUser) amount *= 1f + haki._armamentLevel * 0.05f;
            }

            GainArmamentXp(amount);
        }

        /// <summary>Pawns the player doesn't control use their Haki by themselves when a fight starts. Runs once a second.</summary>
        private void UpdateEnemyPowers(Pawn p)
        {
            if (p.Faction != null && p.Faction.IsPlayer) return;

            var stamina = HakiResource;
            if (stamina == null) return;

            if (InFight(p)) _lastDangerTick = Find.TickManager.TicksGame;

            // First, because the toggles would otherwise eat up its cost
            if (IsConqueror) UseEnemyPressure(p);

            UpdateEnemyToggle(p, stamina, "RimPieceArmamentToggle", HardenMinStamina, ReleaseStamina);
            if (IsConqueror)
            {
                UpdateEnemyToggle(p, stamina, "RimPieceConquerorInfusion", stamina.MaxEnergy * 0.2f, stamina.MaxEnergy * 0.1f);
            }
        }

        private void UseEnemyPressure(Pawn p)
        {
            if (_lastDangerTick != Find.TickManager.TicksGame) return;

            var pressure = LearnedAbility(p, "RimPieceConquerorBlast");
            if (pressure != null && pressure.CanBeActivated(pressure.EnergyCost, out _) && PressureIsWorthIt(p)) pressure.Start();
        }

        private void UpdateEnemyToggle(Pawn p, AbilityResource stamina, string defName, float startAbove, float stopBelow)
        {
            var ability = LearnedAbility(p, defName);
            if (ability == null) return;

            var now = Find.TickManager.TicksGame;
            if (ability.Active)
            {
                if (p.Downed || stamina.energy <= stopBelow || now - _lastDangerTick > CalmDownTicks) ability.End();
            }
            else if (now == _lastDangerTick && stamina.energy >= startAbove && ability.CanBeActivated(0f, out _))
            {
                ability.Start();
            }
        }

        private static TaranMagicFramework.Ability LearnedAbility(Pawn p, string defName)
        {
            var def = DefDatabase<AbilityDef>.GetNamed(defName);
            return p.GetComp<CompAbilities>()?.AllLearnedAbilities.FirstOrDefault(learned => learned.def == def);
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
            return "\n" + (_armamentLevel >= level ? unlocked : $"{locked}: level {level}");
        }
    }
}

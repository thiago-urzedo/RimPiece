using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Haki.Components
{
    // Conqueror's Haki. It can't be trained: it grows with the pawn's other Haki, so it has no XP of its own.
    public partial class CompHaki
    {
        public const int PressureLevel = 12;
        public const int ControlLevel = 20;
        public const int InfusionLevel = 30;

        public const float PressureRadius = 15f;
        public const float PressureCostFraction = 1f / 3f;

        // How strong a will is, for pawns without Haki: combat power divided by this, or their best fighting skill
        private const float CombatPowerPerWill = 6f;

        private const float MaxFaintChance = 0.9f;
        // From ControlLevel on, friends can faint too, but less often and for half as long as enemies
        private const float FriendFaintFactor = 1f / 3f;
        private const float FriendFaintDurationFactor = 0.5f;
        private const float OutburstChance = 0.2f;
        private const int OutburstCooldownTicks = GenDate.TicksPerDay;
        private const int FriendlyStunTicks = 120;
        private const int ClashStunTicks = 120;

        private const float InfusionDamageBonus = 0.5f;
        private const float InfusionPenetration = 0.5f;
        private const float InfusionStunChance = 0.10f;
        // Share of the usual faint chance that each infused hit has on everyone close to the impact
        private const float InfusionFaintFactor = 0.08f;
        private const float InfusionFaintRadius = 2f;
        private const float InfusionFaintRadiusPerLevel = 0.2f;
        private const float InfusionArmorPerLevel = 0.0375f;

        private bool _outburst;
        private int _lastOutburstTick = -999999;

        public int ConquerorLevel => _armamentLevel + _observationLevel;

        public bool IsInfused => parent is Pawn p && p.health.hediffSet.HasHediff(HakiDefOf.RimPieceConquerorInfusion) && IsConqueror;

        public float GetInfusionArmor()
        {
            return _armamentLevel * InfusionArmorPerLevel;
        }

        private static float WillOf(Pawn pawn)
        {
            var will = pawn.kindDef.combatPower / CombatPowerPerWill;
            if (pawn.skills != null)
            {
                will = Mathf.Max(will, pawn.skills.GetSkill(SkillDefOf.Melee).Level, pawn.skills.GetSkill(SkillDefOf.Shooting).Level);
            }

            var haki = pawn.GetComp<CompHaki>();
            if (haki != null && haki.IsHakiUser) will = Mathf.Max(will, haki.ConquerorLevel);
            return will;
        }

        /// <summary>King's Pressure, as used on purpose.</summary>
        public void ReleasePressure()
        {
            ReleasePressure(ConquerorLevel, ConquerorLevel >= ControlLevel);
        }

        private void ReleasePressure(float will, bool controlled)
        {
            var user = (Pawn)parent;
            if (!user.Spawned) return;

            ThrowShockwave(user);

            var victims = user.Map.mapPawns.AllPawnsSpawned
                .Where(other => other != user && !other.Dead && !other.Downed && other.RaceProps.IsFlesh
                                && other.Position.InHorDistOf(user.Position, PressureRadius))
                .ToList();

            foreach (var victim in victims)
            {
                // What happened to an earlier victim can change a later one
                if (victim.Dead || victim.Downed || !victim.Spawned) continue;

                var gap = will - WillOf(victim);
                if (IsFriend(user, victim)) PressFriend(victim, gap, controlled);
                else if (victim.GetComp<CompHaki>()?.IsConqueror == true) Clash(user, victim, gap);
                else if (controlled && gap >= 0f && victim.RaceProps.Animal && victim.InMentalState) Calm(victim);
                else PressEnemy(user, victim, gap);
            }
        }

        // Wild creatures belong to nobody, so nothing holds the pressure back from them
        private static bool IsFriend(Pawn user, Pawn victim)
        {
            return victim.Faction != null && !victim.HostileTo(user);
        }

        // No damage is dealt, so friends and visitors never take it as an attack
        private static void PressFriend(Pawn victim, float gap, bool controlled)
        {
            var isHakiUser = victim.GetComp<CompHaki>()?.IsHakiUser == true;
            if (isHakiUser && gap <= 0f)
            {
                ThrowPressureText(victim, "Resisted", Color.white);
                return;
            }

            if (controlled)
            {
                if (CanFaint(victim) && Rand.Chance(FaintChance(gap) * FriendFaintFactor))
                {
                    Faint(victim, FriendFaintDurationFactor);
                    return;
                }

                Overwhelm(victim, 0.1f);
                return;
            }

            Overwhelm(victim, 0.2f);
            victim.stances?.stunner?.StunFor(FriendlyStunTicks, null, addBattleLog: false);
        }

        private static bool CanFaint(Pawn victim)
        {
            return !victim.IsMutant && !victim.IsEntity && !victim.kindDef.forceDeathOnDowned
                   && victim.GetComp<CompHaki>()?.IsConqueror != true;
        }

        private static float FaintChance(float gap)
        {
            return Mathf.Clamp((gap - 4f) * 0.04f, 0f, MaxFaintChance);
        }

        private static void Faint(Pawn victim, float durationFactor = 1f)
        {
            ThrowPressureText(victim, "Fainted!", Color.red);
            var hediff = HediffMaker.MakeHediff(HakiDefOf.RimPieceFainted, victim);
            var timer = hediff.TryGetComp<HediffComp_Disappears>();
            if (timer != null) timer.ticksToDisappear = Mathf.RoundToInt(timer.ticksToDisappear * durationFactor);
            victim.health.AddHediff(hediff);
        }

        private static void PressEnemy(Pawn user, Pawn victim, float gap)
        {
            if (CanFaint(victim) && Rand.Chance(FaintChance(gap)))
            {
                Faint(victim);
            }
            else if (gap > -4f && Rand.Chance(Mathf.Clamp(0.5f + gap * 0.06f, 0f, 0.95f)))
            {
                ThrowPressureText(victim, "Overwhelmed!", Color.red);
                Overwhelm(victim, 0.4f);
                victim.stances?.stunner?.StunFor(Mathf.Clamp(3f + gap * 0.25f, 1.5f, 8f).SecondsToTicks(), user);
            }
            else if (gap > -8f)
            {
                ThrowPressureText(victim, "Shaken", Color.yellow);
                Overwhelm(victim, 0.2f);
            }
            else
            {
                ThrowPressureText(victim, "Resisted", Color.white);
            }
        }

        private static void Calm(Pawn animal)
        {
            ThrowPressureText(animal, "Calmed", Color.white);
            animal.MentalState.RecoverFromState();
            Overwhelm(animal, 0.2f);
        }

        private static void Clash(Pawn user, Pawn rival, float gap)
        {
            ThrowPressureText(rival, "Haki clash!", Color.red);
            ThrowClash(user, rival);
            if (gap >= 0f) rival.stances?.stunner?.StunFor(ClashStunTicks, user);
            if (gap <= 0f) user.stances?.stunner?.StunFor(ClashStunTicks, rival);
        }

        /// <summary>Weakens a will to at least this severity.</summary>
        private static void Overwhelm(Pawn victim, float severity)
        {
            var hediff = victim.health.hediffSet.GetFirstHediffOfDef(HakiDefOf.RimPieceOverwhelmed);
            if (hediff != null) hediff.Severity = Mathf.Max(hediff.Severity, severity);
            else AddOverwhelmed(victim, severity);
        }

        private static void AddOverwhelmed(Pawn victim, float severity)
        {
            var hediff = HediffMaker.MakeHediff(HakiDefOf.RimPieceOverwhelmed, victim);
            hediff.Severity = severity;
            victim.health.AddHediff(hediff);
        }

        /// <summary>Each infused hit wears down the victim's will a little more.</summary>
        public void CrushWill(Pawn victim, HitKind kind)
        {
            if (victim.Dead || !victim.RaceProps.IsFlesh || victim.IsMutant || victim.IsEntity) return;
            if (victim.GetComp<CompHaki>()?.IsConqueror == true) return;

            var severity = Mathf.Clamp(0.15f + (ConquerorLevel - WillOf(victim)) * 0.005f, 0.03f, 0.25f);
            if (kind == HitKind.Gun) severity *= GunBonusFactor;

            var hediff = victim.health.hediffSet.GetFirstHediffOfDef(HakiDefOf.RimPieceOverwhelmed);
            if (hediff != null) hediff.Severity += severity;
            else AddOverwhelmed(victim, severity);
        }

        /// <summary>Lightning on whatever an infused melee strike landed on, unless the clash already shows it.</summary>
        public void ThrowStrike(Vector3 position, Map map, bool clash)
        {
            if (clash) return;

            var growth = Mathf.InverseLerp(InfusionLevel, MaxLevel * 2, ConquerorLevel);
            ThrowEffect(HakiDefOf.RimPieceConquerorStrike, position, map, Mathf.Lerp(2.5f, 6.5f, growth));
        }

        /// <summary>Lightning between two Conquerors. The stronger they are together, the bigger it gets.</summary>
        public static void ThrowClash(Pawn attacker, Pawn rival)
        {
            if (!attacker.Spawned || !rival.Spawned) return;

            var levels = (attacker.GetComp<CompHaki>()?.ConquerorLevel ?? 0) + (rival.GetComp<CompHaki>()?.ConquerorLevel ?? 0);
            var size = Mathf.Lerp(6f, 18f, Mathf.InverseLerp(PressureLevel * 2, MaxLevel * 4, levels));
            var middle = (attacker.DrawPos + rival.DrawPos) / 2f;

            ThrowEffect(HakiDefOf.RimPieceConquerorClash, middle, attacker.Map, size);
            ThrowEffect(HakiDefOf.RimPieceConquerorFlash, middle, attacker.Map, size * 0.3f);
            if (attacker.Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.04f);
        }

        /// <summary>The will behind an infused hit can knock out weak-willed pawns close to the impact.</summary>
        public void KnockOutNearby(IntVec3 center, Map map, HitKind kind)
        {
            if (map == null) return;

            var user = (Pawn)parent;
            var radius = InfusionFaintRadius + InfusionFaintRadiusPerLevel * Mathf.Max(0, ConquerorLevel - InfusionLevel);
            var share = InfusionFaintFactor * (kind == HitKind.Gun ? GunBonusFactor : 1f);

            var victims = map.mapPawns.AllPawnsSpawned
                .Where(other => other != user && !other.Dead && !other.Downed && other.RaceProps.IsFlesh
                                && other.Position.InHorDistOf(center, radius) && CanFaint(other))
                .ToList();

            foreach (var victim in victims)
            {
                var friend = IsFriend(user, victim);
                var chance = FaintChance(ConquerorLevel - WillOf(victim)) * share * (friend ? FriendFaintFactor : 1f);
                if (Rand.Chance(chance)) Faint(victim, friend ? FriendFaintDurationFactor : 1f);
            }
        }

        /// <summary>Untrained Conquerors can burst out without meaning to when an enemy brings them down.</summary>
        private void TryOutburst()
        {
            if (!IsConqueror || ConquerorLevel >= PressureLevel) return;

            var now = Find.TickManager.TicksGame;
            if (now - _lastOutburstTick < OutburstCooldownTicks || !Rand.Chance(OutburstChance)) return;

            // The game is still in the middle of dealing damage, so the next Haki tick does the rest
            _lastOutburstTick = now;
            _outburst = true;
        }

        private void FinishOutburst(Pawn p)
        {
            _outburst = false;
            if (p.Dead || !IsConqueror) return;

            HakiDefOf.RimPieceSoundConquerorBlast.PlayOneShot(new TargetInfo(p.Position, p.Map));
            ReleasePressure(PressureLevel, controlled: false);
            Messages.Message($"{p.LabelShort}'s will burst out as they fell!", p,
                p.HostileTo(Faction.OfPlayer) ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.PositiveEvent, historical: false);
        }

        /// <summary>Whether an enemy Conqueror should let it out now: against a group, or when hurt.</summary>
        private bool PressureIsWorthIt(Pawn p)
        {
            var foes = p.Map.mapPawns.AllPawnsSpawned.Count(other =>
                !other.Downed && other.RaceProps.IsFlesh && other.Position.InHorDistOf(p.Position, PressureRadius) && other.HostileTo(p));
            return foes >= 2 || (foes == 1 && p.health.summaryHealth.SummaryHealthPercent < 0.6f);
        }

        private static void ThrowShockwave(Pawn source)
        {
            if (!source.Spawned) return;

            ThrowEffect(HakiDefOf.RimPieceConquerorShockwave, source.DrawPos, source.Map, 1f);
            if (source.Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(0.1f);
        }

        // Turned at random, so no two of them look the same
        private static void ThrowEffect(FleckDef def, Vector3 position, Map map, float size)
        {
            if (map == null || !position.ShouldSpawnMotesAt(map)) return;

            var effect = FleckMaker.GetDataStatic(position, map, def, size);
            effect.rotation = Rand.Range(0f, 360f);
            map.flecks.CreateFleck(effect);
        }

        private static void ThrowPressureText(Pawn victim, string text, Color color)
        {
            if (victim.Spawned) MoteMaker.ThrowText(victim.DrawPos, victim.Map, text, color);
        }

        public string ConquerorSummary()
        {
            var level = ConquerorLevel;
            var text = $"Combined level: {level} (Armament + Observation)\nIt can't be trained directly. It grows with the user's other Haki.\n";

            text += level < PressureLevel
                ? $"\nOutburst: {OutburstChance:P0} to burst out when an enemy brings them down\nKing's Pressure: combined level {PressureLevel}"
                : $"\nKing's Pressure: makes weak enemies faint and stuns stronger ones within {PressureRadius:F0} tiles, for a third of maximum stamina";
            text += level < ControlLevel
                ? $"\nControl: combined level {ControlLevel} (until then, friends are briefly stunned)"
                : "\nControl: friends are usually only shaken, but weak-willed ones can faint, tame animals included. Enraged animals calm down";
            text += level < InfusionLevel
                ? $"\nConqueror's Infusion: combined level {InfusionLevel}"
                : $"\nConqueror's Infusion: {InfusionSummary()}";
            return text;
        }

        public string InfusionSummary()
        {
            return $"+{InfusionDamageBonus:P0} damage and armor penetration (guns a quarter of it), {InfusionStunChance:P0} to stun, "
                   + $"+{GetInfusionArmor():P0} armor, each hit slows and weakens the victim, and has a small chance to knock out weak-willed pawns nearby";
        }

        private void ExposeConqueror()
        {
            Scribe_Values.Look(ref _outburst, "outburst", false);
            Scribe_Values.Look(ref _lastOutburstTick, "lastOutburstTick", -999999);
        }
    }
}

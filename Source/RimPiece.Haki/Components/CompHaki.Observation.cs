using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using TaranMagicFramework;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    // Observation Haki. The senses are always on and free; stamina is only spent when they save the pawn from a hit.
    public partial class CompHaki
    {
        public const int EvasionLevel = 6;
        public const int PresenceSenseLevel = 10;
        public const int FutureSightLevel = 14;

        private const float FocusDrain = 5f;
        private const float FocusMultiplier = 1.5f;
        private const float FocusDodgePoints = 10f;
        private const float AccuracyPointsPerLevel = 0.5f;
        private const float FocusAccuracyPoints = 5f;
        private const float MaxEvasionChance = 0.8f;
        private const float DullSensesFactor = 0.5f;
        private const float VitalSaveCost = 15f;

        // Longer than the one second between scans, so a sensed enemy stays revealed while in range
        private const int RevealTicks = 90;
        private const int AlertCooldownTicks = GenDate.TicksPerDay;

        private static readonly AccessTools.FieldRef<HediffComp_Invisibility, int> LastDisrupted =
            AccessTools.FieldRefAccess<HediffComp_Invisibility, int>("lastDisrupted");

        // Shared, so several Haki users don't all announce the same enemy
        private static readonly Dictionary<Pawn, int> LastAlertTick = new Dictionary<Pawn, int>();
        private static Game _alertGame;

        private readonly List<Pawn> _hiddenPresences = new List<Pawn>();

        public bool IsFocused => parent is Pawn p && p.health.hediffSet.HasHediff(HakiDefOf.RimPieceObservationHaki);

        /// <summary>How well the senses work right now: 1 normally, less when asleep or in a mental break, 0 when off.</summary>
        public float Awareness
        {
            get
            {
                if (!IsHakiUser || !(parent is Pawn p) || p.Dead || p.Downed) return 0f;
                if (p.health.hediffSet.HasHediff(HakiDefOf.RimPieceHakiExhaustion)) return 0f;

                var awareness = 1f;
                if (!p.Awake()) awareness *= DullSensesFactor;
                if (p.InMentalState) awareness *= DullSensesFactor;
                return awareness;
            }
        }

        /// <summary>Added to the melee dodge stat, which counts in points: 1 point is worth 1 Melee level.</summary>
        public float GetDodgePoints()
        {
            var points = (float)_observationLevel;
            if (IsFocused) points += FocusDodgePoints;
            return points * Awareness;
        }

        /// <summary>Added to melee hit chance and shooting accuracy: 1 point is worth 1 Melee or Shooting level.</summary>
        public float GetAccuracyPoints()
        {
            var points = _observationLevel * AccuracyPointsPerLevel;
            if (IsFocused) points += FocusAccuracyPoints;
            return points * Awareness;
        }

        public float GetAimDelayFactor()
        {
            return 1f - _observationLevel / (float)MaxLevel * 0.40f * Awareness;
        }

        public float GetTrapAvoidance()
        {
            return Mathf.Min(0.10f + _observationLevel * 0.04f, 0.95f) * Awareness;
        }

        public float GetEvasionChance()
        {
            return _observationLevel < EvasionLevel ? 0f : FutureSightChance(_observationLevel * 0.025f);
        }

        public float GetBlastEvasionChance()
        {
            return _observationLevel < FutureSightLevel ? 0f : GetEvasionChance();
        }

        public float GetVitalSaveChance()
        {
            return _observationLevel < FutureSightLevel ? 0f : FutureSightChance(0.5f);
        }

        public float GetPresenceRadius()
        {
            return _observationLevel < PresenceSenseLevel ? 0f : (2f + _observationLevel) * 1.3f * Awareness;
        }

        private float FutureSightChance(float chance)
        {
            if (IsFocused) chance *= FocusMultiplier;
            return Mathf.Min(chance, MaxEvasionChance) * Awareness;
        }

        /// <summary>Rolls to evade a projectile or a blast, paying the stamina if it works.</summary>
        public bool TryEvade(float chance, float damage, Thing instigator)
        {
            if (!Rand.Chance(chance) || !TrySpendStamina(Mathf.Clamp(damage * 0.5f, 5f, 30f))) return false;

            ThrowSenseText(_observationLevel >= FutureSightLevel ? "Future Sight!" : "Evaded!");
            GainXpFromThreat(damage * 1.2f, instigator);
            return true;
        }

        /// <summary>Rolls to turn a hit to the brain or heart into a hit to the torso.</summary>
        public bool TrySaveVitals(DamageInfo dinfo)
        {
            if (!Rand.Chance(GetVitalSaveChance()) || !TrySpendStamina(VitalSaveCost)) return false;

            ThrowSenseText("Vital avoided!");
            GainXpFromThreat(dinfo.Amount * 1.6f, dinfo.Instigator);
            return true;
        }

        public bool TryAvoidTrap(Building_Trap trap)
        {
            if (!Rand.Chance(GetTrapAvoidance())) return false;

            ThrowSenseText("Trap sensed!");
            GainXpFromThreat(15f, trap);
            return true;
        }

        /// <summary>Only real enemies teach anything, so colonists can't train on each other or on their own traps.</summary>
        public void GainXpFromThreat(float amount, Thing threat)
        {
            if (threat != null && parent.HostileTo(threat)) GainObservationXp(amount);
        }

        private bool TrySpendStamina(float cost)
        {
            var resource = HakiResource;
            if (resource == null || resource.energy < cost) return false;

            resource.energy -= cost;
            return true;
        }

        private AbilityResource HakiResource => parent.GetComp<CompAbilities>()
            ?.GetAbilityResource(DefDatabase<AbilityResourceDef>.GetNamed("RimPieceHakiResource"));

        private void ThrowSenseText(string text)
        {
            if (parent.Spawned) MoteMaker.ThrowText(parent.DrawPos, parent.Map, text, Color.cyan);
        }

        /// <summary>Keeps the Health tab entries on Haki users only.</summary>
        private void UpdateInfoHediffs(Pawn p)
        {
            UpdateInfoHediff(p, HakiDefOf.RimPieceArmamentMastery, IsHakiUser);
            UpdateInfoHediff(p, HakiDefOf.RimPieceObservationSenses, IsHakiUser);
            UpdateInfoHediff(p, HakiDefOf.RimPieceConquerorWill, IsConqueror);
        }

        private static void UpdateInfoHediff(Pawn p, HediffDef def, bool wanted)
        {
            var hediff = p.health.hediffSet.GetFirstHediffOfDef(def);
            if (wanted && hediff == null) p.health.AddHediff(def);
            else if (!wanted && hediff != null) p.health.RemoveHediff(hediff);
        }

        /// <summary>Finds hostiles the player can't see, and forces invisible ones into view. Runs once a second.</summary>
        private void SensePresences(Pawn p)
        {
            _hiddenPresences.Clear();
            if (p.Faction == null || !p.Faction.IsPlayer) return;

            var radius = GetPresenceRadius();
            if (radius <= 0f) return;

            Pawn newlySensed = null;
            foreach (var other in p.Map.GetComponent<HiddenPawnsMapComponent>().HiddenPawns)
            {
                if (!other.Spawned || other.Map != p.Map || !other.Position.InHorDistOf(p.Position, radius)) continue;
                if (other.Downed || !other.HostileTo(p)) continue;

                var invisibility = other.GetInvisibilityComp();
                var wasHidden = other.Position.Fogged(p.Map) || (invisibility != null && !invisibility.PsychologicallyVisible);

                if (invisibility != null)
                {
                    // Set ahead of time because some kinds of invisibility have no recovery time of their own
                    LastDisrupted(invisibility) =
                        Find.TickManager.TicksGame + RevealTicks - invisibility.Props.recoverFromDisruptedTicks;
                }

                if (!wasHidden) continue;

                _hiddenPresences.Add(other);
                if (ShouldAlertAbout(other)) newlySensed = other;
            }

            if (newlySensed != null)
            {
                Messages.Message($"{p.LabelShort} senses a hostile presence hiding nearby.",
                    new LookTargets(p, newlySensed), MessageTypeDefOf.ThreatSmall, historical: false);
            }
        }

        private static bool ShouldAlertAbout(Pawn enemy)
        {
            if (_alertGame != Current.Game)
            {
                LastAlertTick.Clear();
                _alertGame = Current.Game;
            }

            var now = Find.TickManager.TicksGame;
            if (LastAlertTick.TryGetValue(enemy, out var last) && now - last < AlertCooldownTicks) return false;

            LastAlertTick[enemy] = now;
            return true;
        }

        public override void PostDrawExtraSelectionOverlays()
        {
            base.PostDrawExtraSelectionOverlays();
            if (!(parent is Pawn p) || !p.Spawned || p.Faction == null || !p.Faction.IsPlayer) return;

            foreach (var presence in _hiddenPresences)
            {
                if (presence.Spawned && presence.Map == p.Map)
                {
                    GenDraw.DrawCircleOutline(presence.DrawPos, 0.8f, SimpleColor.Red);
                }
            }
        }

        public string ObservationSummary()
        {
            var awareness = Awareness;
            var text = awareness <= 0f ? "Senses: off (downed or exhausted)"
                : awareness < 1f ? $"Senses: dulled to {awareness:P0} (asleep or mental break)"
                : "Senses: always on";

            text += $"\n\nMelee dodge: +{GetDodgePoints():F0} points";
            text += $"\nMelee and shooting accuracy: +{GetAccuracyPoints():F1} points";
            text += $"\nAiming time: x{GetAimDelayFactor():F2}";
            text += $"\nTrap avoidance: {GetTrapAvoidance():P0}";
            text += Unlock(EvasionLevel, $"Evade projectiles: {GetEvasionChance():P0}", "Evade projectiles");
            text += Unlock(PresenceSenseLevel, $"Sense hidden enemies: {GetPresenceRadius():F0} tiles", "Sense hidden enemies");
            text += Unlock(FutureSightLevel,
                $"Future Sight: evade blasts {GetBlastEvasionChance():P0}, protect vitals {GetVitalSaveChance():P0}",
                "Future Sight and Focus");
            return text + "\n\nEach evaded hit costs stamina.";
        }

        private string Unlock(int level, string unlocked, string locked)
        {
            return "\n" + (_observationLevel >= level ? unlocked : $"{locked}: level {level}");
        }
    }
}

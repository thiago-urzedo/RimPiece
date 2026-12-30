namespace RimPiece.Haki.Components
{
    // What the Haki page says about each Haki and each skill. A locked skill has no numbers yet, so it only says what it does.
    public partial class CompHaki
    {
        public string ArmamentOverview()
        {
            var guard = GetGuardReduction();
            return "Armor made of willpower.\n\n"
                   + (guard <= 0f ? "Guard: off (downed or exhausted)" : $"Guard: {guard:P0} less damage taken, always on")
                   + "\n\nWhen two hardened users clash, the weaker one loses 10% of their bonuses per level of difference."
                   + "\n\nGain XP by fighting enemies while hardened, and a little from any hit they land. Stronger enemies give more.";
        }

        public string DescribeHardening()
        {
            return "Coats the body and weapon in black. Uses stamina while it is on.\n"
                   + $"\nMelee, bows and thrown weapons: +{GetDamageBonus():P0} damage, +{GetPenetrationBonus():P0} armor penetration"
                   + $"\nGuns: +{GetDamageBonus() * GunBonusFactor:P0} damage, +{GetPenetrationBonus() * GunBonusFactor:P0} armor penetration"
                   + $"\nUnarmed: +{GetUnarmedBonusDamage():F1} extra damage"
                   + $"\nArmor: +{GetArmorBonus():P0}"
                   + $"\nDamage taken: a further {GetHardeningReduction():P0} less";
        }

        public string DescribeEmission()
        {
            return "Hardened melee hits can release Haki and knock the enemy back."
                   + (ArmamentLevel < EmissionLevel ? "" : $"\n\nChance: {GetEmissionChance():P0}\nTiles pushed: {GetEmissionDistance()}");
        }

        public string DescribeRyuo()
        {
            return "Hardened melee hits can flow past armor and ignore it."
                   + (ArmamentLevel < RyuoLevel ? "" : $"\n\nChance: {GetRyuoChance():P0}");
        }

        public string DescribeInternalDestruction()
        {
            return "Ryuo also damages one of the enemy's organs.";
        }

        public string ObservationOverview()
        {
            var awareness = Awareness;
            return "Feels the presence and the intent of others.\n\n"
                   + (awareness <= 0f ? "Senses: off (downed or exhausted)"
                       : awareness < 1f ? $"Senses: dulled to {awareness:P0} (asleep or mental break)"
                       : "Senses: always on")
                   + "\n\nEach evaded hit costs stamina."
                   + "\n\nGain XP by fighting enemies, evading their attacks, meditating and hunting.";
        }

        public string DescribeKeenSenses()
        {
            return "Feels an attack coming, and where to strike. Always on, for free.\n"
                   + $"\nMelee dodge: +{GetDodgePoints():F0} points"
                   + $"\nMelee and shooting accuracy: +{GetAccuracyPoints():F1} points"
                   + $"\nAiming time: x{GetAimDelayFactor():F2}"
                   + $"\nTrap avoidance: {GetTrapAvoidance():P0}";
        }

        public string DescribeEvasion()
        {
            return "Steps out of the way of bullets and arrows. Each one evaded costs stamina."
                   + (ObservationLevel < EvasionLevel ? "" : $"\n\nChance: {GetEvasionChance():P0}");
        }

        public string DescribePresenceSense()
        {
            return "Feels hidden enemies nearby and reveals them."
                   + (ObservationLevel < PresenceSenseLevel ? "" : $"\n\nRange: {GetPresenceRadius():F0} tiles");
        }

        public string DescribeFutureSight()
        {
            return "Sees a moment ahead: can evade blasts, and turn a hit to the brain or heart into a hit to the torso."
                   + " Observation Focus sharpens the senses even more, but drains stamina quickly."
                   + (ObservationLevel < FutureSightLevel ? "" : $"\n\nEvade blasts: {GetBlastEvasionChance():P0}\nProtect vitals: {GetVitalSaveChance():P0}");
        }

        public string ConquerorOverview()
        {
            return "The will of a king, which few people are born with."
                   + $"\n\nCombined level: {ConquerorLevel} (Armament + Observation)"
                   + "\n\nIt can't be trained directly. It grows with the user's other Haki.";
        }

        public string DescribePressure()
        {
            var text = $"Makes weak enemies faint and stuns stronger ones within {PressureRadius:F0} tiles, for a third of maximum stamina.";
            return ConquerorLevel >= PressureLevel ? text
                : text + $"\n\nUntil then: {OutburstChance:P0} to burst out by itself when an enemy brings the user down.";
        }

        public string DescribeControl()
        {
            return "King's Pressure usually only shakes friends, but weak-willed ones can still faint, tame animals included. Enraged animals calm down."
                   + (ConquerorLevel >= ControlLevel ? "" : "\n\nUntil then, friends are briefly stunned.");
        }

        public string DescribeInfusion()
        {
            return ConquerorLevel >= InfusionLevel
                ? "Coats attacks in Conqueror's Haki.\n\n" + InfusionSummary()
                : "Coats attacks in Conqueror's Haki: much more damage, armor penetration and armor, and hits that stun, slow and weaken.";
        }
    }
}

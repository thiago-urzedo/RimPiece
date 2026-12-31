using RimPiece.Core.Powers;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        private static readonly float[] RivalArmamentShares = { 0.4f, 0.5f, 0.6f };

        private bool _isRival;

        public bool IsRival => _isRival;
        private bool IsEnemyRival => _isRival && EnemyPowers.ActsAlone((Pawn)parent);

        public void BecomeRival(int combinedLevel, bool conqueror)
        {
            var p = (Pawn)parent;
            _levelsInitialized = true;
            _isRival = true;

            if (conqueror && !IsConqueror) p.genes.AddGene(ConqGeneDef, xenogene: false);
            if (!IsHakiUser) p.story.traits.GainTrait(new Trait(HakiUserTrait));

            var armament = Mathf.Clamp(Mathf.RoundToInt(combinedLevel * RivalArmamentShares.RandomElement()), combinedLevel - MaxLevel, MaxLevel);
            _armament.Set(armament, 0f);
            _observation.Set(combinedLevel - armament, 0f);

            UpdateAbilities(p, announceAwakening: false);
            Stamina.Fill();
        }

        public string RivalStyle => ArmamentLevel == ObservationLevel ? "balanced in both kinds"
            : ArmamentLevel > ObservationLevel ? "strongest in Armament"
            : "strongest in Observation";

        private void ExposeRival()
        {
            Scribe_Values.Look(ref _isRival, "isRival");
        }
    }
}

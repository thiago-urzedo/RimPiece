using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Energy
{
    /// <summary>
    /// Energy that a pawn spends on powers, with a stat as its maximum. It starts full.
    /// Each module keeps its own pools and decides when they drain and refill. Save one with Scribe_Deep, passing the pawn and the stat.
    /// </summary>
    public class EnergyPool : IExposable
    {
        private readonly Pawn _pawn;
        private readonly StatDef _maxStat;
        private float _current;

        public EnergyPool(Pawn pawn, StatDef maxStat)
        {
            _pawn = pawn;
            _maxStat = maxStat;

            // While a save is loading the pawn isn't ready for stats yet, and the saved value comes next anyway
            if (Scribe.mode == LoadSaveMode.Inactive) Fill();
        }

        /// <summary>For a pool that is built again from a saved value.</summary>
        public EnergyPool(Pawn pawn, StatDef maxStat, float current)
        {
            _pawn = pawn;
            _maxStat = maxStat;
            _current = current;
        }

        public float Current => _current;
        public int Max => Mathf.Max(0, (int)_pawn.GetStatValue(_maxStat));
        public float Percent => Max <= 0 ? 0f : Mathf.Clamp01(_current / Max);

        /// <summary>Pays the whole cost, or nothing when there isn't enough.</summary>
        public bool TrySpend(float cost)
        {
            if (_current < cost) return false;

            _current -= cost;
            return true;
        }

        public void Refill(float amount)
        {
            _current = Mathf.Min(_current + amount, Max);
        }

        public void Fill()
        {
            _current = Max;
        }

        public void Empty()
        {
            _current = 0f;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref _current, "current");
        }
    }
}

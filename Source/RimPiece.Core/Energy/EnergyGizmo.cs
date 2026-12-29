using UnityEngine;
using Verse;

namespace RimPiece.Core.Energy
{
    /// <summary>Shows an EnergyPool as a bar next to the ability buttons. Keep one per pool instead of making a new one each frame.</summary>
    public class EnergyGizmo : Gizmo_Slider
    {
        private readonly EnergyPool _pool;
        private readonly string _title;
        private readonly string _tooltip;

        public EnergyGizmo(EnergyPool pool, string title, string tooltip, Color color)
        {
            _pool = pool;
            _title = title;
            _tooltip = tooltip;
            BarColor = color;
        }

        protected override Color BarColor { get; }
        protected override string Title => _title;
        protected override float ValuePercent => _pool.Percent;
        protected override string BarLabel => $"{_pool.Current:F0} / {_pool.Max}";
        protected override string GetTooltip() => _tooltip;

        // The base game's bar can also be dragged to set a target, which energy doesn't have
        protected override float Target { get; set; }
        protected override bool DraggingBar { get; set; }
    }
}

using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>The RimPiece tab. Each power draws its own page, and inner tabs appear when the pawn has more than one.</summary>
    public class ITabPowers : ITab
    {
        private const float Margin = 10f;
        private const float InnerTabsHeight = 32f;

        // Stays the same when another pawn is selected
        private static string _selected;

        public ITabPowers()
        {
            size = new Vector2(300f, 200f);
            labelKey = "RimPieceTab";
            tutorTag = "RimPiece";
        }

        private Pawn SelectedPawn => SelObject as Pawn ?? (SelObject as Corpse)?.InnerPawn;

        public override bool IsVisible => PowerUtility.PowersOf(SelectedPawn).Count > 0;

        private static IPower CurrentOf(List<IPower> powers)
        {
            return powers.Find(power => power.PowerLabel == _selected) ?? powers.FirstOrFallback();
        }

        protected override void UpdateSize()
        {
            base.UpdateSize();
            var powers = PowerUtility.PowersOf(SelectedPawn);
            var current = CurrentOf(powers);
            if (current == null) return;

            size = current.PowerPageSize;
            // The extra margin keeps the inner tabs clear of the close button
            if (powers.Count > 1) size.y += InnerTabsHeight + Margin;
        }

        protected override void FillTab()
        {
            var powers = PowerUtility.PowersOf(SelectedPawn);
            var current = CurrentOf(powers);
            if (current == null) return;

            var page = new Rect(0f, 0f, size.x, size.y);
            if (powers.Count > 1)
            {
                page.yMin += InnerTabsHeight + Margin;

                var tabs = new List<TabRecord>();
                foreach (var power in powers)
                {
                    var label = power.PowerLabel;
                    tabs.Add(new TabRecord(label, () => _selected = label, power == current));
                }

                TabDrawer.DrawTabs(page.ContractedBy(Margin, 0f), tabs, 110f);
            }

            var inner = page.ContractedBy(Margin);
            Widgets.BeginGroup(inner);
            current.DrawPowerPage(inner.AtZero());
            Widgets.EndGroup();
        }
    }
}

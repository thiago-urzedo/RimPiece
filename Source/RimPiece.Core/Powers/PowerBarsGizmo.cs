using System.Collections.Generic;
using RimPiece.Core.UI;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>One paper card next to the ability buttons, with a labelled energy bar for each power the pawn has.</summary>
    public class PowerBarsGizmo : Gizmo
    {
        private const float Width = 172f;
        private const float Margin = 11f;

        public List<IPower> Powers = new List<IPower>();

        public PowerBarsGizmo()
        {
            // Before the buttons, like the base game's own bars
            Order = -100f;
        }

        public override float GetWidth(float maxWidth) => Width;

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            var panel = new Rect(topLeft.x, topLeft.y, Width, Height);
            Poster.Card(panel);

            var single = Powers.Count == 1;
            var inner = panel.ContractedBy(4f);
            var rowHeight = inner.height / Powers.Count;
            for (var i = 0; i < Powers.Count; i++)
            {
                DrawPower(new Rect(inner.x, inner.y + i * rowHeight, inner.width, rowHeight), Powers[i], single);
            }

            return new GizmoResult(GizmoState.Clear);
        }

        private static void DrawPower(Rect row, IPower power, bool single)
        {
            Poster.Hover(row, power.PowerBarTooltip);

            // The label's line, then the bar with the numbers in it
            var labelHeight = single ? 20f : 14f;
            var barHeight = single ? 22f : 16f;
            var gap = single ? 4f : 1f;
            var top = Mathf.Round(row.center.y - (labelHeight + gap + barHeight) / 2f);
            var line = new Rect(row.x + Margin - 4f, top, row.width - (Margin - 4f) * 2f, labelHeight);
            Poster.Label(line, power.PowerLabel, single ? PosterFont.Large : PosterFont.Medium);

            var energy = power.PowerEnergy;
            Poster.Bar(new Rect(line.x, line.yMax + gap, line.width, barHeight), energy.Percent, power.PowerBarColor,
                $"{energy.Current:F0} / {energy.Max}");
        }
    }
}

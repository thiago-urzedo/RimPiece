using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>One panel next to the ability buttons, with a labelled energy bar for each power the pawn has.</summary>
    [StaticConstructorOnStartup]
    public class PowerBarsGizmo : Gizmo
    {
        private const float Width = 160f;

        private static readonly Texture2D EmptyTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.03f, 0.035f, 0.05f));
        private static readonly Dictionary<Color, Texture2D> BarTextures = new Dictionary<Color, Texture2D>();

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
            Widgets.DrawWindowBackground(panel);

            var single = Powers.Count == 1;
            var inner = single ? panel.ContractedBy(8f) : new Rect(panel.x + 8f, panel.y + 3f, panel.width - 16f, panel.height - 8f);
            var rowHeight = inner.height / Powers.Count;

            for (var i = 0; i < Powers.Count; i++)
            {
                var row = new Rect(inner.x, inner.y + i * rowHeight, inner.width, rowHeight);
                DrawPower(row, Powers[i], single);
            }

            Text.Font = GameFont.Small;
            return new GizmoResult(GizmoState.Clear);
        }

        private static void DrawPower(Rect row, IPower power, bool single)
        {
            if (Mouse.IsOver(row)) Widgets.DrawHighlight(row);

            Text.Font = single ? GameFont.Small : GameFont.Tiny;
            Widgets.Label(new Rect(row.x, row.y, row.width, Text.LineHeight), power.PowerLabel);

            var bar = row;
            bar.yMin += single ? Text.LineHeight + 8f : Text.LineHeight - 2f;

            var energy = power.PowerEnergy;
            Widgets.FillableBar(bar, energy.Percent, TextureFor(power.PowerBarColor), EmptyTex, doBorder: true);

            Text.Anchor = TextAnchor.MiddleCenter;
            // Taller than the bar, so the small font isn't cut off
            Widgets.Label(bar.ExpandedBy(0f, 4f), $"{energy.Current:F0} / {energy.Max}");
            Text.Anchor = TextAnchor.UpperLeft;

            TooltipHandler.TipRegion(row, power.PowerBarTooltip);
        }

        private static Texture2D TextureFor(Color color)
        {
            if (!BarTextures.TryGetValue(color, out var texture))
            {
                texture = SolidColorMaterials.NewSolidColorTexture(color);
                BarTextures[color] = texture;
            }

            return texture;
        }
    }
}

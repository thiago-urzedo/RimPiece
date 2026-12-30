using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>Pieces that the pages of the RimPiece tab share.</summary>
    public static class PowerWidgets
    {
        /// <summary>An XP bar with its label in the 20 pixels above it.</summary>
        public static void LevelBar(Rect rect, string label, LevelTrack track, Color barColor, string tooltip)
        {
            Widgets.Label(new Rect(rect.x, rect.y - 20f, rect.width, 20f), label);
            Widgets.DrawBoxSolid(rect, new Color(0.2f, 0.2f, 0.2f));

            var fillRect = rect;
            fillRect.width *= Mathf.Clamp01(track.Xp / track.MaxXp);
            Widgets.DrawBoxSolid(fillRect, barColor);
            Widgets.DrawBox(rect);

            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(rect, track.IsMax ? "MAX" : $"{track.Xp:F0} / {track.MaxXp:F0}");
            Text.Anchor = TextAnchor.UpperLeft;

            if (!tooltip.NullOrEmpty()) TooltipHandler.TipRegion(rect, tooltip);
        }
    }
}

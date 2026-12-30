using RimPiece.Core.Powers;
using RimPiece.Haki.Components;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.UI
{
    /// <summary>The Haki page of the RimPiece tab.</summary>
    public static class HakiPage
    {
        public static readonly Vector2 Size = new Vector2(300f, 200f);

        public static void Draw(Rect rect, CompHaki haki)
        {
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0, 0, rect.width, 30), "Haki Mastery");
            Text.Font = GameFont.Small;

            var currentY = 55f;

            PowerWidgets.LevelBar(new Rect(0, currentY, rect.width, 24f), $"Armament (Lv {haki.ArmamentLevel})",
                haki.Armament, Color.black,
                haki.ArmamentSummary() + "\n\nGain XP by fighting enemies while hardened, and a little from any hit they land. Stronger enemies give more.");

            currentY += 50f;

            PowerWidgets.LevelBar(new Rect(0, currentY, rect.width, 24f), $"Observation (Lv {haki.ObservationLevel})",
                haki.Observation, Color.black,
                haki.ObservationSummary() + "\n\nGain XP by fighting enemies, evading their attacks, meditating and hunting.");

            if (!haki.IsConqueror) return;

            currentY += 40f;
            var status = haki.ConquerorLevel >= CompHaki.PressureLevel ? "Awakened" : "Dormant";
            var conquerorRect = new Rect(0, currentY, rect.width, 24f);

            Widgets.Label(conquerorRect, $"Conqueror's Haki: {status}");
            TooltipHandler.TipRegion(conquerorRect, haki.ConquerorSummary());
        }
    }
}

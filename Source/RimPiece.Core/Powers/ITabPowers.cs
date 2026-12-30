using System.Collections.Generic;
using RimPiece.Core.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>
    /// The RimPiece tab: a wanted poster of the pawn. Each power fills the lower part with its own page,
    /// and the strip above the poster switches between them.
    /// </summary>
    public class ITabPowers : ITab
    {
        private const float Width = 560f;
        private const float HeaderHeight = 40f;
        private const float Edge = 8f;
        private const float SideMargin = 24f;
        private const float WantedHeight = 92f;
        private const float WantedGap = 5f;
        private const float PhotoHeight = 184f;
        private const float SmallestPhoto = 110f;
        private const float NameAreaHeight = 118f;
        private const float TopMargin = 14f;
        private const float BottomMargin = 14f;

        // What the game keeps below a tab: the main buttons, the inspect pane and its tab buttons
        private const float ScreenBelowTab = 235f;

        // Stays the same when another pawn is selected
        private static string _selected;

        private float _photoHeight = PhotoHeight;
        private bool _showWanted = true;

        public ITabPowers()
        {
            size = new Vector2(Width, 800f);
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

            // As high as the highest page, so that the poster doesn't jump when you switch
            var page = 0f;
            foreach (var power in PowerUtility.PowersOf(SelectedPawn)) page = Mathf.Max(page, power.PowerPageHeight);
            if (page <= 0f) return;

            // On a small screen the photo shrinks first, then WANTED goes, then the photo, and last the page gets tighter
            var room = Verse.UI.screenHeight - ScreenBelowTab;
            var height = HeaderHeight + NameAreaHeight + page + BottomMargin + Edge;
            _showWanted = height + WantedHeight + WantedGap + SmallestPhoto <= room;
            height += _showWanted ? WantedHeight + WantedGap : TopMargin;

            _photoHeight = Mathf.Min(PhotoHeight, room - height);
            if (_photoHeight < SmallestPhoto) _photoHeight = 0f;

            size = new Vector2(Width, Mathf.Min(height + _photoHeight, room));
        }

        protected override void FillTab()
        {
            var powers = PowerUtility.PowersOf(SelectedPawn);
            var current = CurrentOf(powers);
            if (current == null) return;

            Widgets.DrawBoxSolid(new Rect(0f, 0f, size.x, size.y), Poster.Backdrop);
            DrawHeader(powers, current);

            var sheet = new Rect(Edge, HeaderHeight, size.x - Edge * 2f, size.y - HeaderHeight - Edge);
            Poster.Sheet(sheet);

            var left = sheet.x + SideMargin;
            var width = sheet.width - SideMargin * 2f;
            var y = sheet.y;

            if (_showWanted)
            {
                Poster.Wanted(new Rect(sheet.x, y, sheet.width, WantedHeight));
                y += WantedHeight + WantedGap;
            }
            else
            {
                y += TopMargin;
            }

            if (_photoHeight > 0f)
            {
                Poster.Photo(new Rect(left, y, width, _photoHeight), SelectedPawn);
                y += _photoHeight;
            }

            Poster.DeadOrAlive(new Rect(sheet.x, y, sheet.width, NameAreaHeight));
            PosterFont.PawnName(new Rect(sheet.x + 77f, y + 35f, 390f, 41f), PosterName(SelectedPawn));
            y += NameAreaHeight;

            var page = new Rect(left, y, width, sheet.yMax - BottomMargin - y);
            Widgets.BeginGroup(page);
            current.DrawPowerPage(page.AtZero());
            Widgets.EndGroup();
        }

        private void DrawHeader(List<IPower> powers, IPower current)
        {
            var x = 12f;
            foreach (var power in powers)
            {
                var tab = new Rect(x, 4f, PosterFont.Medium.WidthOf(power.PowerLabel) + 32f, HeaderHeight - 5f);
                var selected = power == current;

                GUI.color = selected || Mouse.IsOver(tab) ? Color.white : Poster.PaleText;
                PosterFont.Medium.Label(tab, power.PowerLabel, TextAnchor.MiddleCenter);
                GUI.color = Color.white;

                if (selected) Widgets.DrawBoxSolid(new Rect(tab.x, tab.yMax - 2f, tab.width, 3f), Poster.Accent);
                if (Widgets.ButtonInvisible(tab)) _selected = power.PowerLabel;
                x += tab.width;
            }

            // The game draws its close button before the tab, so the backdrop covers it. It still works there: this is its picture.
            var close = new Rect(size.x - 22f, 4f, 18f, 18f);
            GUI.color = Mouse.IsOver(close) ? Color.white : Poster.PaleText;
            GUI.DrawTexture(close, Poster.CloseTex);
            GUI.color = Color.white;
        }

        // Such as "MAKO·REYES": the name the player knows, and the family name
        private static string PosterName(Pawn pawn)
        {
            if (!(pawn.Name is NameTriple name)) return pawn.LabelShortCap.ToUpper();

            var first = name.Nick == name.Last ? name.First : name.Nick;
            return (name.Last.NullOrEmpty() || first.NullOrEmpty() ? pawn.LabelShortCap : $"{first}·{name.Last}").ToUpper();
        }
    }
}

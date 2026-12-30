using System.Globalization;
using RimPiece.Core.Powers;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.UI
{
    /// <summary>The wanted poster look: the pieces every RimPiece window is drawn with.</summary>
    [StaticConstructorOnStartup]
    public static class Poster
    {
        public static readonly Color Ink = new Color(0.20f, 0.14f, 0.12f);
        public static readonly Color FadedInk = new Color(0.36f, 0.28f, 0.25f);

        public static readonly Color Backdrop = new Color(0.082f, 0.086f, 0.102f);
        public static readonly Color Accent = new Color(0.78f, 0.25f, 0.18f);
        public static readonly Color PaleText = new Color(0.72f, 0.70f, 0.66f);

        private static readonly Color LineColor = new Color(0.33f, 0.25f, 0.23f, 0.55f);
        private static readonly Color BarBack = new Color(0.24f, 0.15f, 0.11f, 0.28f);
        private static readonly Color DarkBarBack = new Color(0.27f, 0.21f, 0.19f);
        private static readonly Color LockedShade = new Color(0.05f, 0.05f, 0.06f, 0.55f);
        private static readonly Color HoverGlow = new Color(1f, 0.96f, 0.85f, 0.22f);

        // Takes the edge off the game's bright colours, as if the pawn was printed on the paper
        private static readonly Color PhotoColor = new Color(1f, 0.95f, 0.86f);

        private static readonly Texture2D PaperTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Paper");
        private static readonly Texture2D CardTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Card");
        private static readonly Texture2D WantedTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Wanted");
        private static readonly Texture2D DeadOrAliveTex = ContentFinder<Texture2D>.Get("UI/RimPiece/DeadOrAlive");
        private static readonly Texture2D PhotoBackTex = ContentFinder<Texture2D>.Get("UI/RimPiece/PhotoBack");
        public static readonly Texture2D CloseTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Close");
        private static readonly Texture2D IconShadeTex = ContentFinder<Texture2D>.Get("UI/RimPiece/IconShade");
        private static readonly Texture2D DotTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Dot");
        private static readonly Texture2D LockedTex = ContentFinder<Texture2D>.Get("UI/RimPiece/Locked");

        /// <summary>The paper, with its ink border.</summary>
        public static void Sheet(Rect rect)
        {
            GUI.DrawTexture(rect, PaperTex);
        }

        /// <summary>A small paper card, for panels among the game's buttons.</summary>
        public static void Card(Rect rect)
        {
            GUI.DrawTexture(rect, CardTex);
        }

        // Both pictures are as wide as the sheet
        public static void Wanted(Rect rect)
        {
            GUI.DrawTexture(rect, WantedTex);
        }

        /// <summary>DEAD OR ALIVE, the curls and the empty bounty line. The pawn's name goes in the middle.</summary>
        public static void DeadOrAlive(Rect rect)
        {
            GUI.DrawTexture(rect, DeadOrAliveTex);
        }

        /// <summary>The pawn as it looks right now, from the chest up.</summary>
        public static void Photo(Rect rect, Pawn pawn)
        {
            Widgets.DrawBoxSolid(rect, Ink);
            rect = rect.ContractedBy(1f);

            // The backdrop keeps its shape: a lower photo shows less of it
            var backHeight = Mathf.Min(1f, rect.height / rect.width * PhotoBackTex.width / PhotoBackTex.height);
            GUI.DrawTextureWithTexCoords(rect, PhotoBackTex, new Rect(0f, 1f - backHeight, 1f, backHeight));

            // Only the head and chest of a square portrait. The part above is empty for most hair.
            const float above = 0.155f;
            var side = Mathf.Round(rect.height * 1.7f);
            var portrait = PortraitsCache.Get(pawn, new Vector2(side, side), Rot4.South, new Vector3(0f, 0f, 0.3f), 1.25f);
            GUI.color = PhotoColor;
            GUI.DrawTextureWithTexCoords(new Rect(rect.center.x - side / 2f, rect.y, side, rect.height), portrait,
                new Rect(0f, 1f - above - rect.height / side, 1f, rect.height / side));
            GUI.color = Color.white;
        }

        public static void Line(float x, float y, float width)
        {
            Widgets.DrawBoxSolid(new Rect(x, y, width, 1f), LineColor);
        }

        /// <summary>Lights up the area under the mouse and shows its description.</summary>
        public static void Hover(Rect rect, string tooltip)
        {
            if (Mouse.IsOver(rect)) Widgets.DrawBoxSolid(rect, HoverGlow);
            if (!tooltip.NullOrEmpty()) TooltipHandler.TipRegion(rect, tooltip);
        }

        /// <summary>An icon. A locked one is dark and grey.</summary>
        public static void Icon(Rect rect, Texture icon, bool locked = false)
        {
            if (locked)
            {
                GenUI.DrawTextureWithMaterial(rect, icon, TexUI.GrayscaleGUI);
                GUI.color = LockedShade;
                GUI.DrawTexture(rect, IconShadeTex);
                GUI.color = Color.white;
                return;
            }

            GUI.DrawTexture(rect, icon);
        }

        /// <summary>A padlock and the level that opens it, over a locked icon.</summary>
        public static void LockOver(Rect icon, int level)
        {
            GUI.DrawTexture(new Rect(icon.center.x - 8f, icon.center.y - 17f, 16f, 16f), LockedTex);
            PosterFont.Small.Label(new Rect(icon.x, icon.center.y, icon.width, 16f), $"Lv {level}", TextAnchor.MiddleCenter);
        }

        public static string DescribeXp(LevelTrack track)
        {
            return track.IsMax ? "Highest level" : $"{Number(track.Xp)} / {Number(track.MaxXp)} XP";
        }

        // Such as 1,300
        private static string Number(float number)
        {
            return number.ToString("#,0", CultureInfo.InvariantCulture);
        }

        /// <summary>A name with its level right behind it, the progress on the right, and the bar below. It is 34 high.</summary>
        public static void Progress(Rect rect, string name, PosterFont font, string level, string progress, float fill, Color color)
        {
            var line = new Rect(rect.x, rect.y, rect.width, 20f);
            Label(line, progress, PosterFont.Small, TextAnchor.MiddleRight, faded: true);

            Label(line, name, font);
            line.x += font.WidthOf(name) + 9f;
            GUI.color = color;
            PosterFont.Medium.Label(line, level);
            GUI.color = Color.white;

            Bar(new Rect(rect.x, rect.y + 24f, rect.width, 8f), fill, color);
        }

        public static void Progress(Rect rect, string name, PosterFont font, string level, LevelTrack track, Color color)
        {
            Progress(rect, name, font, level, DescribeXp(track), track.IsMax ? 1f : track.Xp / track.MaxXp, color);
        }

        /// <summary>A bar with round ends, for something between 0 (empty) and 1 (full).</summary>
        public static void Bar(Rect rect, float fill, Color color)
        {
            Bar(rect, fill, color, BarBack);
        }

        /// <summary>A taller bar with white text inside. Its empty part is dark, so that the text reads on both parts.</summary>
        public static void Bar(Rect rect, float fill, Color color, string text)
        {
            Bar(rect, fill, color, DarkBarBack);
            PosterFont.Small.Label(rect, text, TextAnchor.MiddleCenter);
        }

        private static void Bar(Rect rect, float fill, Color color, Color back)
        {
            Pill(rect, back);
            if (fill <= 0f) return;

            // Never narrower than its round ends
            rect.width = Mathf.Max(rect.width * Mathf.Clamp01(fill), rect.height);
            Pill(rect, color);
        }

        // A bar with round ends: half a dot on each side
        private static void Pill(Rect rect, Color color)
        {
            var end = rect.height / 2f;
            GUI.color = color;
            GUI.DrawTextureWithTexCoords(new Rect(rect.x, rect.y, end, rect.height), DotTex, new Rect(0f, 0f, 0.5f, 1f));
            GUI.DrawTexture(new Rect(rect.x + end, rect.y, rect.width - rect.height, rect.height), BaseContent.WhiteTex);
            GUI.DrawTextureWithTexCoords(new Rect(rect.xMax - end, rect.y, end, rect.height), DotTex, new Rect(0.5f, 0f, 0.5f, 1f));
            GUI.color = Color.white;
        }

        public static void Label(Rect rect, string text, PosterFont font, TextAnchor anchor = TextAnchor.MiddleLeft, bool faded = false)
        {
            GUI.color = faded ? FadedInk : Ink;
            font.Label(rect, text, anchor);
            GUI.color = Color.white;
        }

        /// <summary>One line in the game's own font and the current colour. Leaves the text settings as they were.</summary>
        public static void GameLabel(Rect rect, string text, GameFont font, TextAnchor anchor)
        {
            var oldFont = Text.Font;
            var oldAnchor = Text.Anchor;
            var oldWrap = Text.WordWrap;

            Text.Font = font;
            Text.Anchor = anchor;
            Text.WordWrap = false;

            // The game cuts text that is taller than its rect
            var height = Mathf.Max(rect.height, Text.LineHeight);
            Widgets.Label(new Rect(rect.x, rect.center.y - height / 2f, rect.width, height), text);

            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            Text.WordWrap = oldWrap;
        }

        public static string Bold(this string text)
        {
            return $"<b>{text}</b>";
        }
    }
}

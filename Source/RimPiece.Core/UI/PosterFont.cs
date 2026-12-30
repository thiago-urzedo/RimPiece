using UnityEngine;
using Verse;

namespace RimPiece.Core.UI
{
    /// <summary>
    /// The poster's own fonts. The game can't load a font file, so each font is a picture of its letters,
    /// 16 to a row, twice as large as they are normally drawn.
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class PosterFont
    {
        private const int PerRow = 16;

        /// <summary>Barlow Bold, for headings.</summary>
        public static readonly PosterFont Large = new PosterFont("LettersLarge", PosterLetters.Large, 36f, 48f, 4f, GameFont.Small);

        /// <summary>Barlow Bold, for levels and names.</summary>
        public static readonly PosterFont Medium = new PosterFont("LettersMedium", PosterLetters.Medium, 28f, 48f, 4f, GameFont.Small);

        /// <summary>Barlow Semi Condensed, for everything small.</summary>
        public static readonly PosterFont Small = new PosterFont("LettersSmall", PosterLetters.Small, 27f, 48f, 4f, GameFont.Tiny);

        // Bona Nova SC Bold with its dark edge, for the pawn's name
        private static readonly PosterFont Name = new PosterFont("LettersName", PosterLetters.Name, 90f, 128f, 12f, GameFont.Medium);

        // In parts of the name font's size
        private const float NameCapHeight = 0.68f;
        private const float NameMiddle = 0.71f;

        private readonly Texture2D _atlas;
        private readonly float[] _widths;
        private readonly float _size;
        private readonly float _cell;
        private readonly float _margin;
        private readonly GameFont _fallback;

        private PosterFont(string texture, float[] widths, float size, float cell, float margin, GameFont fallback)
        {
            _atlas = ContentFinder<Texture2D>.Get("UI/RimPiece/" + texture);
            _widths = widths;
            _size = size;
            _cell = cell;
            _margin = margin;
            _fallback = fallback;
        }

        public float WidthOf(string text)
        {
            return Measure(text, out var width) ? width / 2f : Verse.Text.CalcSize(text).x;
        }

        /// <summary>Draws one line in the current colour, narrower if it doesn't fit.</summary>
        public void Label(Rect rect, string text, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            if (!Measure(text, out var width))
            {
                // It has a letter that isn't in the picture, such as a Cyrillic one
                Poster.GameLabel(rect, text, _fallback, anchor);
                return;
            }

            var scale = new Vector2(Mathf.Min(0.5f, rect.width / Mathf.Max(width, 1f)), 0.5f);
            var x = anchor == TextAnchor.MiddleRight ? rect.xMax - width * scale.x
                : anchor == TextAnchor.MiddleCenter ? rect.center.x - width * scale.x / 2f
                : rect.x;

            // On whole pixels, or the letters get blurry
            DrawLetters(text, Mathf.Round(x), Mathf.Round(rect.center.y - _cell * scale.y / 2f), scale);
        }

        /// <summary>The pawn's name in poster lettering, stretched like on a real poster.</summary>
        public static void PawnName(Rect rect, string text)
        {
            if (!Name.Measure(text, out var width))
            {
                GUI.color = Poster.Ink;
                Poster.GameLabel(rect, text.Bold(), GameFont.Medium, TextAnchor.MiddleCenter);
                GUI.color = Color.white;
                return;
            }

            var scale = new Vector2(0f, rect.height / (Name._size * NameCapHeight));
            scale.x = Mathf.Min(scale.y * 1.25f, rect.width / Mathf.Max(width, 1f));
            // A very long name also gets lower, so that it stays readable
            scale.y = Mathf.Min(scale.y, scale.x * 2f);

            GUI.color = Color.white;
            Name.DrawLetters(text, rect.center.x - width * scale.x / 2f, rect.center.y - Name._size * NameMiddle * scale.y, scale);
        }

        private bool Measure(string text, out float width)
        {
            width = 0f;
            foreach (var letter in text)
            {
                var index = PosterLetters.All.IndexOf(letter);
                if (index < 0) return false;
                width += _widths[index];
            }

            return true;
        }

        private void DrawLetters(string text, float x, float y, Vector2 scale)
        {
            if (Event.current.type != EventType.Repaint) return;

            foreach (var letter in text)
            {
                var index = PosterLetters.All.IndexOf(letter);
                var part = new Rect(index % PerRow * _cell / _atlas.width, 1f - (index / PerRow + 1) * _cell / _atlas.height,
                    _cell / _atlas.width, _cell / _atlas.height);
                GUI.DrawTextureWithTexCoords(new Rect(x - _margin * scale.x, y, _cell * scale.x, _cell * scale.y), _atlas, part);
                x += _widths[index] * scale.x;
            }
        }
    }
}

using RimPiece.Core.UI;
using RimPiece.Haki.Components;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.UI
{
    [StaticConstructorOnStartup]
    public static class SignatureRow
    {
        private const float IconSize = 48f;
        private const float Gap = 6f;

        private static readonly Texture2D[] Icons = { HakiPage.Tex("RaimeiHakke"), HakiPage.Tex("GalaxyImpact"), HakiPage.Tex("Kamusari") };

        public static void Draw(Rect rect, CompHaki haki)
        {
            Poster.Line(rect.x, rect.y, rect.width);
            rect.yMin += 4f;

            var title = new Rect(rect.x + 3f, rect.y, rect.width - 6f, 18f);
            Poster.Label(title, "Signature Move", PosterFont.Medium);
            Poster.Label(title, haki.Signature == SignatureMove.None ? "Choose one, forever" : "Chosen", PosterFont.Small, TextAnchor.MiddleRight, faded: true);

            var moves = SignatureMoveInfo.All;
            var width = (rect.width - Gap * (moves.Length - 1)) / moves.Length;
            for (var i = 0; i < moves.Length; i++)
            {
                DrawCard(new Rect(rect.x + i * (width + Gap), title.yMax + 2f, width, IconSize + 6f), moves[i], Icons[i], haki);
            }
        }

        private static void DrawCard(Rect rect, SignatureMoveInfo move, Texture2D icon, CompHaki haki)
        {
            var chosen = haki.Signature == move.Move;
            var canChoose = haki.CanChoose(move) && haki.parent.Faction == Faction.OfPlayer;
            var bright = chosen || canChoose;

            Poster.Hover(rect, Tooltip(move, haki, chosen, canChoose));
            var picture = new Rect(rect.x + 3f, rect.y + 3f, IconSize, IconSize);
            if (chosen) Poster.Glow(picture);
            Poster.Icon(picture, icon, !bright);

            var text = new Rect(picture.xMax + 8f, picture.y + 5f, rect.xMax - picture.xMax - 10f, 18f);
            Poster.Label(text, move.Label, PosterFont.Medium, faded: !bright);
            text.y += 20f;
            Poster.Label(text, Status(move, haki, chosen), PosterFont.Small, faded: true);

            if (canChoose && Widgets.ButtonInvisible(rect)) AskToChoose(move, icon, haki);
        }

        private static string Status(SignatureMoveInfo move, CompHaki haki, bool chosen)
        {
            if (chosen) return "Signature";
            return haki.ConquerorLevel < move.Level ? $"Lv {move.Level}, {move.Weapon}" : move.Weapon.CapitalizeFirst();
        }

        private static string Tooltip(SignatureMoveInfo move, CompHaki haki, bool chosen, bool canChoose)
        {
            var text = $"{move.Label.Bold()}\n\n{move.Description}\n\nNeeds: {move.Weapon}\nUnlocks at combined level {move.Level}.";
            if (chosen) return text + "\n\nThis is their signature move.";
            if (haki.Signature != SignatureMove.None) return text + "\n\nThey already chose another signature move.";
            return canChoose ? text + "\n\nClick to choose it. The choice is permanent." : text;
        }

        private static void AskToChoose(SignatureMoveInfo move, Texture2D icon, CompHaki haki)
        {
            var name = haki.parent.LabelShort;
            Find.WindowStack.Add(new PosterConfirm(move.Label, $"Make this {name}'s signature move?\n\nThe choice is permanent. {name} will never learn the other two.",
                "Choose it", icon, () => haki.ChooseSignature(move)));
        }
    }
}

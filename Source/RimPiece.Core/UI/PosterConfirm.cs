using System;
using UnityEngine;
using Verse;
using Verse.Sound;
using RimWorld;

namespace RimPiece.Core.UI
{
    public class PosterConfirm : Window
    {
        private const float ButtonHeight = 34f;
        private const float Edge = 22f;

        private readonly string _title;
        private readonly string _text;
        private readonly string _yes;
        private readonly Texture2D _icon;
        private readonly Action _confirmed;

        public PosterConfirm(string title, string text, string yes, Texture2D icon, Action confirmed)
        {
            _title = title;
            _text = text;
            _yes = yes;
            _icon = icon;
            _confirmed = confirmed;
            doWindowBackground = false;
            drawShadow = false;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
            forcePause = true;
        }

        public override Vector2 InitialSize => new Vector2(460f, 236f);
        protected override float Margin => 0f;

        public override void DoWindowContents(Rect rect)
        {
            Poster.Card(rect);
            var inner = rect.ContractedBy(Edge);

            var icon = new Rect(inner.x, inner.y, 84f, 84f);
            Poster.Icon(icon, _icon);

            var x = icon.xMax + 16f;
            Poster.Label(new Rect(x, inner.y, inner.xMax - x, 26f), _title, PosterFont.Large);
            GUI.color = Poster.Ink;
            Text.Font = GameFont.Small;
            Widgets.Label(new Rect(x, inner.y + 32f, inner.xMax - x, inner.height - ButtonHeight - 38f), _text);
            GUI.color = Color.white;

            var button = new Rect(inner.x, inner.yMax - ButtonHeight, (inner.width - 14f) / 2f, ButtonHeight);
            if (Button(button, "Not yet", Poster.FadedInk)) Close();
            button.x = inner.xMax - button.width;
            if (Button(button, _yes, Poster.Accent)) Accept();
        }

        public override void OnAcceptKeyPressed()
        {
            Accept();
            Event.current.Use();
        }

        private void Accept()
        {
            Close(false);
            SoundDefOf.Click.PlayOneShotOnCamera();
            _confirmed();
        }

        private static bool Button(Rect rect, string text, Color color)
        {
            Widgets.DrawBoxSolid(rect, color);
            Poster.Hover(rect, null);
            PosterFont.Medium.Label(rect, text, TextAnchor.MiddleCenter);
            return Widgets.ButtonInvisible(rect);
        }
    }
}

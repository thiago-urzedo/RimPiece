using RimPiece.Core.Energy;
using RimPiece.Core.Powers;
using RimPiece.Haki.UI;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Components
{
    // How Haki appears in Core's shared bar panel and RimPiece tab.
    public partial class CompHaki : IPower
    {
        private static readonly Color StaminaColor = new Color(0.75f, 0.08f, 0.08f);

        public bool HasPower => IsHakiUser;
        public int PowerOrder => 0;
        public string PowerLabel => "RimPieceHaki".Translate();
        public EnergyPool PowerEnergy => Stamina;
        public Color PowerBarColor => StaminaColor;
        public string PowerBarTooltip => "RimPieceHakiStaminaDesc".Translate();
        public float PowerPageHeight => HakiPage.HeightFor(this);

        public void DrawPowerPage(Rect rect)
        {
            HakiPage.Draw(rect, this);
        }
    }
}

using RimPiece.Core.Energy;
using UnityEngine;

namespace RimPiece.Core.Powers
{
    /// <summary>
    /// A kind of power a pawn can have, such as Haki or a Devil Fruit. Put it on a ThingComp or a Gene:
    /// Core then finds it by itself, and shows its bar and its page in the RimPiece tab.
    /// </summary>
    public interface IPower
    {
        // False hides the bar and the page
        bool HasPower { get; }

        // Lowest first
        int PowerOrder { get; }

        // Short, because it names both the bar and the inner tab
        string PowerLabel { get; }

        EnergyPool PowerEnergy { get; }
        Color PowerBarColor { get; }
        string PowerBarTooltip { get; }

        // How high the page would like to be. It gets less on a small screen, and more next to a higher page.
        float PowerPageHeight { get; }
        void DrawPowerPage(Rect rect);
    }
}

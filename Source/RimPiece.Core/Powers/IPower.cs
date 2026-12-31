using RimPiece.Core.Energy;
using UnityEngine;

namespace RimPiece.Core.Powers
{
    public interface IPower
    {
        bool HasPower { get; }

        int PowerOrder { get; }

        string PowerLabel { get; }

        EnergyPool PowerEnergy { get; }
        Color PowerBarColor { get; }
        string PowerBarTooltip { get; }

        float PowerPageHeight { get; }
        void DrawPowerPage(Rect rect);
    }
}

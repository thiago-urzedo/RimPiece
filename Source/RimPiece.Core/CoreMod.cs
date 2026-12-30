using RimPiece.Core.Powers;
using Verse;

namespace RimPiece.Core
{
    [StaticConstructorOnStartup]
    public static class CoreMod
    {
        static CoreMod()
        {
            Log.Message("[Rim Piece] Entering the Grand Line...");
            HumanTabs.Add<ITabPowers>();
        }
    }
}

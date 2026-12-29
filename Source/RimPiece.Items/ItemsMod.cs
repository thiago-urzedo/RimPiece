using Verse;

namespace RimPiece.Items
{
    // Swords, guns and clothing go in this module. It has no items yet.
    [StaticConstructorOnStartup]
    public static class ItemsMod
    {
        static ItemsMod()
        {
            Log.Message("[Rim Piece] Items module loaded.");
        }
    }
}

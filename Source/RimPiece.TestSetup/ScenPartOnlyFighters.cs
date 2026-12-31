using RimWorld;
using Verse;

namespace RimPiece.TestSetup
{
    public class ScenPartOnlyFighters : ScenPart
    {
        public override bool AllowPlayerStartingPawn(Pawn pawn, bool tryingToRedress, PawnGenerationRequest req)
        {
            return !pawn.WorkTagIsDisabled(WorkTags.Violent);
        }
    }
}

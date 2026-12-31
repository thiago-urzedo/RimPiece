using Verse.AI;

namespace RimPiece.DevilFruits.Zoan
{
    public class MentalStateZoanBerserk : MentalState_Berserk
    {
        public override void MentalStateTick(int delta)
        {
            if (ZoanForms.Of(pawn)?.Form.awakened != true)
            {
                RecoverFromState();
                return;
            }

            base.MentalStateTick(delta);
        }

        public override void PostEnd()
        {
            base.PostEnd();
            ZoanForms.Of(pawn)?.FeelPainAgain();
        }
    }
}

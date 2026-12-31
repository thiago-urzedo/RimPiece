using RimPiece.DevilFruits.Abilities;
using UnityEngine;

namespace RimPiece.DevilFruits.Effects
{
    public class FlyingFireFist : FireShot
    {
        private const float SizePerWidth = 1.2f;

        protected override int AftermathTicks => 80;

        protected override float StreamWidth => CompAbilityFireFist.HalfWidthAt(Level) * 1.35f;

        protected override void Fly()
        {
            FireEffects.FeedStream(Position.ToVector3Shifted(), Front, Map, StreamWidth);
            FireEffects.Trail(Front, Map, Angle, Age, Level, CompAbilityFireFist.HalfWidthAt(Level));
        }

        protected override void Hit()
        {
            FireEffects.Impact(Front, Map, Level, CompAbilityFireFist.BurstRadiusAt(Level));
        }

        protected override void Linger()
        {
            FireEffects.Aftershock(Front, Map, Level, CompAbilityFireFist.BurstRadiusAt(Level), TicksSinceImpact);
        }

        protected override void DrawFlight(Vector3 position)
        {
            var facesLeft = Angle > 180f;
            var size = SizePerWidth * CompAbilityFireFist.HalfWidthAt(Level) * 2f * Mathf.Lerp(0.6f, 1f, Age / 6f);
            DrawPicture(def.graphicData.Graphic, Seconds, position, Angle + (facesLeft ? 90f : -90f), size,
                size * def.graphicData.drawSize.y / def.graphicData.drawSize.x, facesLeft);
        }
    }
}

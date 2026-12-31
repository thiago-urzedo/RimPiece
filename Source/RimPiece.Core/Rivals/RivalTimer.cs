using Verse;

namespace RimPiece.Core.Rivals
{
    public class RivalTimer : GameComponent
    {
        public int LastRivalTick = -9999999;

        public RivalTimer(Game game)
        {
        }

        public static RivalTimer Current => Verse.Current.Game?.GetComponent<RivalTimer>();

        public override void ExposeData()
        {
            Scribe_Values.Look(ref LastRivalTick, "lastRivalTick", -9999999);
        }
    }
}

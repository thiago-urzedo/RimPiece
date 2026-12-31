using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    public class HiddenPawnsMapComponent : MapComponent
    {
        private const int RefreshTicks = 60;

        private readonly List<Pawn> _hidden = new List<Pawn>();
        private int _lastRefresh = -RefreshTicks;

        public HiddenPawnsMapComponent(Map map) : base(map)
        {
        }

        public List<Pawn> HiddenPawns
        {
            get
            {
                var now = Find.TickManager.TicksGame;
                if (now - _lastRefresh >= RefreshTicks)
                {
                    _lastRefresh = now;
                    Refresh();
                }

                return _hidden;
            }
        }

        private void Refresh()
        {
            _hidden.Clear();
            foreach (var pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (pawn.Position.Fogged(map) || pawn.GetInvisibilityComp() != null) _hidden.Add(pawn);
            }
        }
    }
}

using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    /// <summary>
    /// Lists the pawns on a map that the player may not see: invisible ones, and those in unexplored areas.
    /// All Haki users share it, so the whole map is searched at most once a second, and only while somebody can sense.
    /// </summary>
    public class HiddenPawnsMapComponent : MapComponent
    {
        private const int RefreshTicks = 60;

        private readonly List<Pawn> _hidden = new List<Pawn>();
        private int _lastRefresh = -RefreshTicks;

        public HiddenPawnsMapComponent(Map map) : base(map)
        {
        }

        /// <summary>Up to a second old, so check that a pawn is still spawned and hidden before using it.</summary>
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
                // Pawns with invisibility stay listed while revealed, so that they can be kept revealed
                if (pawn.Position.Fogged(map) || pawn.GetInvisibilityComp() != null) _hidden.Add(pawn);
            }
        }
    }
}

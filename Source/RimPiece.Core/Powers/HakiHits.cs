using System;
using Verse;

namespace RimPiece.Core.Powers
{
    /// <summary>
    /// Lets other modules ask whether a hit is strengthened by Haki. The Haki module sets the check,
    /// so without that module the answer is always no.
    /// </summary>
    public static class HakiHits
    {
        public static Func<DamageInfo, Thing, bool> Check;

        /// <summary>Ask at the start of TakeDamage. Later, a melee strike can no longer be recognised.</summary>
        public static bool CarriesHaki(DamageInfo dinfo, Thing victim)
        {
            return Check != null && Check(dinfo, victim);
        }
    }
}

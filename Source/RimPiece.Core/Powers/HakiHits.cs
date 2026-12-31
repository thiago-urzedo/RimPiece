using System;
using Verse;

namespace RimPiece.Core.Powers
{
    public static class HakiHits
    {
        public static Func<DamageInfo, Thing, bool> Check;

        public static Action<Pawn, Thing, DamageInfo> Strike;

        public static void StrikeInMelee(Pawn attacker, Thing victim, DamageInfo dinfo)
        {
            if (Strike != null) Strike(attacker, victim, dinfo);
            else victim.TakeDamage(dinfo);
        }

        public static bool CarriesHaki(DamageInfo dinfo, Thing victim)
        {
            return Check != null && Check(dinfo, victim);
        }
    }
}

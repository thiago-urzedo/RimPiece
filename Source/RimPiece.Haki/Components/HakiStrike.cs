using Verse;

namespace RimPiece.Haki.Components
{
    public static class HakiStrike
    {
        private static Thing _attacker;
        private static Thing _victim;

        public static bool IsStriking(Thing attacker, Thing victim) => attacker != null && _attacker == attacker && _victim == victim;

        public static void Deal(Thing victim, DamageInfo dinfo)
        {
            var attackerBefore = _attacker;
            var victimBefore = _victim;
            _attacker = dinfo.Instigator;
            _victim = victim;
            try
            {
                victim.TakeDamage(dinfo);
            }
            finally
            {
                _attacker = attackerBefore;
                _victim = victimBefore;
            }
        }
    }
}

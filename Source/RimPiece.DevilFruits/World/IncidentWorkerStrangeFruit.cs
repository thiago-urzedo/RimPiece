using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.World
{
    public class IncidentWorkerStrangeFruit : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return base.CanFireNowSub(parms) && parms.target is Map map && DevilFruitWorld.Current.CanHaveStrangeFruit(map);
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            var fruit = DevilFruitWorld.Current.MakeStrangeFruit((Map)parms.target);
            if (fruit == null) return false;

            SendStandardLetter(parms, fruit, fruit.def.label.Named("FRUIT"));
            return true;
        }
    }
}

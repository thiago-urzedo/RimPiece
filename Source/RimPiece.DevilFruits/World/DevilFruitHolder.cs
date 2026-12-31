using System.Linq;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimPiece.DevilFruits.World
{
    public class DevilFruitHolder : IExposable
    {
        public ThingDef Fruit;
        public Thing Thing;
        public Map Map;
        public IntVec3 Cell = IntVec3.Invalid;
        public int DiedAt = -1;

        public GeneDevilFruit Power => (Thing as Pawn)?.genes?.GenesListForReading.OfType<GeneDevilFruit>()
            .FirstOrDefault(gene => !gene.IsCopy && gene.Item == Fruit);

        private bool HasBody => Thing is Pawn pawn && (!pawn.Dead || pawn.Corpse is { Destroyed: false });

        public void RememberPlace()
        {
            if (Thing == null || Thing is Pawn && !HasBody) return;
            Map = Thing.MapHeld;
            Cell = Thing.PositionHeld;
        }

        public bool IsGone(int ticksInBody)
        {
            if (Thing == null || Thing.Discarded) return true;
            if (!(Thing is Pawn pawn)) return Thing.Destroyed || IsLostItem;

            if (Power == null) return true;
            if (!pawn.Dead)
            {
                DiedAt = -1;
                return pawn.Destroyed;
            }

            if (DiedAt < 0) DiedAt = Find.TickManager.TicksGame;
            return !HasBody || FruitUtility.FruitsOf(pawn).Count > 1 || Find.TickManager.TicksGame >= DiedAt + ticksInBody;
        }

        // Items carried off by visitors and raiders stay in the inventory of pawns the player never sees again
        private bool IsLostItem
        {
            get
            {
                if (Thing.Spawned) return false;
                if (Thing.ParentHolder == null) return true;

                var carrier = (Thing.ParentHolder as Pawn_InventoryTracker)?.pawn ?? (Thing.ParentHolder as Pawn_CarryTracker)?.pawn;
                return carrier != null && carrier.Faction != Faction.OfPlayer && carrier.ParentHolder == null && carrier.IsWorldPawn();
            }
        }

        public void ExposeData()
        {
            Scribe_Defs.Look(ref Fruit, "fruit");
            Scribe_References.Look(ref Thing, "thing", saveDestroyedThings: true);
            Scribe_References.Look(ref Map, "map");
            Scribe_Values.Look(ref Cell, "cell", IntVec3.Invalid);
            Scribe_Values.Look(ref DiedAt, "diedAt", -1);
        }
    }
}

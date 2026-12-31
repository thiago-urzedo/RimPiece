using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace RimPiece.DevilFruits.World
{
    public static class DevilFruitDebugActions
    {
        [DebugAction("Rim Piece", "List Devil Fruits", allowedGameStates = AllowedGameStates.Playing)]
        private static void List()
        {
            var world = DevilFruitWorld.Current;
            foreach (var fruit in FruitUtility.AllItems)
            {
                var holders = world.Holders.Where(holder => holder.Fruit == fruit).Select(holder => holder.Thing.ToStringSafe()).ToCommaList();
                Log.Message($"[Rim Piece] {fruit.label}: {(world.IsFree(fruit) ? "free" : holders.NullOrEmpty() ? "waiting for rebirth" : holders)}");
            }
        }

        [DebugAction("Rim Piece", "End rebirth waits", allowedGameStates = AllowedGameStates.Playing)]
        private static void EndWaiting()
        {
            DevilFruitWorld.Current.EndWaiting();
        }

        [DebugAction("Rim Piece", "Trade ship with Devil Fruit", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void TradeShip()
        {
            var fruit = DevilFruitWorld.Current.TakeFree();
            if (fruit == null)
            {
                Messages.Message("No Devil Fruit is free in the world.", MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            var ship = new TradeShip(DefDatabase<TraderKindDef>.GetNamed("Orbital_Exotic"));
            Find.CurrentMap.passingShipManager.AddShip(ship);
            ship.GenerateThings();
            ship.GetDirectlyHeldThings().TryAdd(fruit);
        }
    }
}

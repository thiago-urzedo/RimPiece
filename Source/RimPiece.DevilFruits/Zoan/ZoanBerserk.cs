using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public static class ZoanBerserk
    {
        public const int RiseTicks = 90;

        private const float FirstChance = 0.5f;
        private const float LessPerControl = 0.05f;
        private const float LeastChance = 0.05f;
        private const float DownedChance = 0.3f;

        private const int CombatTicks = 2500;
        private const int RiseCooldownTicks = 60000;

        public static bool Active(Pawn pawn)
        {
            return pawn.MentalStateDef == FruitDefOf.RimPieceZoanBerserk;
        }

        public static float AwakeningChance(Pawn pawn)
        {
            var controlled = FruitUtility.FruitOf(pawn)?.TimesControlled ?? 0;
            return Mathf.Max(LeastChance, FirstChance - LessPerControl * controlled) * Weakness(pawn);
        }

        public static float RisingChance(Pawn pawn)
        {
            return DownedChance * Weakness(pawn);
        }

        private static float Weakness(Pawn pawn)
        {
            return 1f - Mathf.Clamp01(HakiWill.Of(pawn));
        }

        public static void OnAwakened(Pawn pawn)
        {
            var fruit = FruitUtility.FruitOf(pawn);
            if (fruit == null || !pawn.Spawned) return;

            if (Rand.Chance(AwakeningChance(pawn))) Start(pawn, "The beast inside the fruit took over during the awakening.");
            else fruit.TimesControlled++;
        }

        public static bool RollRise(Pawn pawn)
        {
            var now = Find.TickManager.TicksGame;
            var fruit = FruitUtility.FruitOf(pawn);
            if (fruit == null || !pawn.Spawned || now < fruit.NextRiseTick || FruitUtility.WhyPowerless(pawn) != null) return false;
            return now - pawn.mindState.lastHarmTick <= CombatTicks && Rand.Chance(RisingChance(pawn));
        }

        public static bool Rise(Pawn pawn, HediffZoanForm form)
        {
            if (!pawn.Spawned || !form.CloseWoundsToStand()) return false;

            FruitUtility.FruitOf(pawn).NextRiseTick = Find.TickManager.TicksGame + RiseCooldownTicks;
            return Start(pawn, "The beast inside the fruit refused to stay down.");
        }

        public static bool Start(Pawn pawn, string reason)
        {
            return pawn.mindState.mentalStateHandler.TryStartMentalState(FruitDefOf.RimPieceZoanBerserk, reason, forced: true,
                forceWake: true);
        }

        public static string Describe(Pawn pawn)
        {
            var text = $"Chance to go berserk when awakening: {AwakeningChance(pawn).ToStringPercent()}"
                       + $"\nChance to go berserk when downed in this form: {RisingChance(pawn).ToStringPercent()}";
            var will = Mathf.Clamp01(HakiWill.Of(pawn));
            if (will > 0f) text += $"\nHaki lowers both by {will.ToStringPercent()}.";
            return text;
        }
    }
}

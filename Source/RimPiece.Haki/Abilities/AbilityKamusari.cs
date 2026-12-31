using System.Linq;
using RimPiece.Core.Effects;
using RimPiece.Haki.Components;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Abilities
{
    public class CompPropertiesKamusari : CompProperties_AbilityEffect
    {
        public CompPropertiesKamusari()
        {
            compClass = typeof(CompAbilityKamusari);
        }
    }

    public class CompAbilityKamusari : CompAbilityHaki
    {
        private static readonly Color Red = new Color(1f, 0.12f, 0.1f);

        private static readonly SignatureMoveInfo Move = SignatureMoveInfo.Of(SignatureMove.Kamusari);

        protected override float CostFraction => CompHaki.KamusariCostFraction;

        protected override string WhyNot()
        {
            return Move.FitsWeaponOf(User) ? base.WhyNot() : "Needs a blade, like a sword or an axe";
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            return target.Cell != User.Position && base.Valid(target, throwMessages);
        }

        public override bool IsWorthUsingOn(Pawn target)
        {
            var arc = CompHaki.KamusariArc(User.Position, AngleTo(target), User.Map).ToHashSet();
            var hit = User.Map.mapPawns.AllPawnsSpawned.Where(pawn => pawn != User && !pawn.Downed && arc.Contains(pawn.Position)).ToList();
            return arc.Contains(target.Position) && hit.Count(pawn => pawn.HostileTo(User)) > hit.Count(pawn => pawn.Faction == User.Faction);
        }

        protected override void Use(LocalTargetInfo target)
        {
            Haki.ReleaseKamusari(target);
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            if (target.IsValid && target.Cell != User.Position)
            {
                GenDraw.DrawFieldEdges(CompHaki.KamusariArc(User.Position, AngleTo(target), User.Map).ToList(), Red);
                GenDraw.DrawRadiusRing(User.Position, CompHaki.KamusariFaintRadius);
            }
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Casting || !User.Spawned || !(User.stances.curStance is Stance_Warmup warmup) || !User.IsHashIntervalTick(3)) return;

            var charge = 1f - Mathf.Clamp01((float)warmup.ticksLeft / parent.def.verbProperties.warmupTime.SecondsToTicks());
            var blade = User.DrawPos - Quaternion.AngleAxis(AngleTo(warmup.focusTarg), Vector3.up) * Vector3.forward * 0.6f;
            FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, blade, User.Map, Mathf.Lerp(0.8f, 3f, charge), color: Red.ToTransparent(0.3f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, blade + Gen.RandomHorizontalVector(Mathf.Lerp(0.3f, 0.9f, charge)), User.Map,
                Mathf.Lerp(0.6f, 1.5f, charge), rotation: Rand.Range(0f, 360f));
        }

        public override string ExtraTooltipPart()
        {
            return Move.FitsWeaponOf(User) ? $"{base.ExtraTooltipPart()}\nDamage: {Haki.GetKamusariDamage():F0}" : base.ExtraTooltipPart();
        }

        private float AngleTo(LocalTargetInfo target)
        {
            return (target.Cell - User.Position).AngleFlat;
        }
    }
}

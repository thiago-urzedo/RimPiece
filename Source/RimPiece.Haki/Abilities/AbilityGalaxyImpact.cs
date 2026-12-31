using System.Linq;
using RimPiece.Core.Abilities;
using RimPiece.Core.Effects;
using RimPiece.Haki.Components;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.Abilities
{
    public class CompPropertiesGalaxyImpact : CompProperties_AbilityEffect
    {
        public CompPropertiesGalaxyImpact()
        {
            compClass = typeof(CompAbilityGalaxyImpact);
        }
    }

    public class CompAbilityGalaxyImpact : CompAbilityHaki, ICompAbilityEffectOnJumpCompleted
    {
        private const int WorthyFoes = 2;

        private static readonly Color Red = new Color(1f, 0.12f, 0.1f);

        private static readonly SignatureMoveInfo Move = SignatureMoveInfo.Of(SignatureMove.GalaxyImpact);

        protected override float CostFraction => CompHaki.GalaxyCostFraction;

        protected override string WhyNot()
        {
            return Move.FitsWeaponOf(User) ? base.WhyNot() : "Needs bare hands, without any weapon";
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            return VerbLeap.CanLand(User, target, throwMessages) && base.Valid(target, throwMessages);
        }

        public override bool IsWorthUsingOn(Pawn target)
        {
            var near = User.Map.mapPawns.AllPawnsSpawned
                .Where(pawn => pawn != User && !pawn.Downed && pawn.Position.InHorDistOf(target.Position, Haki.GetGalaxyRadius())).ToList();
            var foes = near.Count(pawn => pawn.HostileTo(User));
            return foes >= WorthyFoes && foes > near.Count(pawn => pawn.Faction == User.Faction);
        }

        public void OnJumpCompleted(IntVec3 origin, LocalTargetInfo target)
        {
            Haki.ReleaseGalaxyImpact();
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            var landing = VerbLeap.LandingCell(User, target);
            if (landing.IsValid) GenDraw.DrawRadiusRing(landing, Haki.GetGalaxyRadius(), Red);
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Casting || !User.Spawned || !(User.stances.curStance is Stance_Warmup warmup)) return;

            var charge = 1f - Mathf.Clamp01((float)warmup.ticksLeft / parent.def.verbProperties.warmupTime.SecondsToTicks());
            var fist = User.DrawPos + new Vector3(0.3f, 0f, 0.1f);
            if (User.IsHashIntervalTick(3))
            {
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, fist, User.Map, Mathf.Lerp(0.8f, 5f, charge * charge), color: Red.ToTransparent(0.35f));
                FleckThrower.Throw(HakiDefOf.RimPieceClashGlow, fist, User.Map, Mathf.Lerp(0.3f, 1.3f, charge), color: Color.white.ToTransparent(0.4f));
            }

            if (!User.IsHashIntervalTick(charge > 0.5f ? 4 : 9)) return;

            var spot = fist + Gen.RandomHorizontalVector(Mathf.Lerp(0.5f, 1.8f, charge));
            FleckThrower.Throw(HakiDefOf.RimPieceClashCrackle, spot, User.Map, Mathf.Lerp(0.6f, 1.6f, charge), rotation: Rand.Range(0f, 360f));
            FleckThrower.Throw(HakiDefOf.RimPieceClashStar, fist, User.Map, Mathf.Lerp(0.4f, 1.6f, charge), rotation: Rand.Range(0f, 90f), color: Red);
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nDamage: {Haki.GetGalaxyDamage():F0} in the center, less toward the edge\nRadius: {Haki.GetGalaxyRadius():F1} tiles";
        }
    }
}

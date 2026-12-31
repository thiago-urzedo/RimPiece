using System.Collections.Generic;
using RimPiece.Core.Powers;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Armory.SeaStone
{
    public class Handcuffs : Apparel
    {
        private const float NeverByChoice = -1000f;
        private const float BreakStaminaShare = 0.5f;

        public static Handcuffs On(Pawn pawn)
        {
            var worn = pawn?.apparel?.WornApparel;
            if (worn == null) return null;

            foreach (var apparel in worn)
            {
                if (apparel is Handcuffs handcuffs) return handcuffs;
            }

            return null;
        }

        public static bool CanPutOn(Pawn target)
        {
            if (!target.RaceProps.Humanlike || target.Dead || target.apparel == null || On(target) != null) return false;
            if (!ApparelUtility.HasPartsToWear(target, ArmoryDefOf.RimPieceKairosekiHandcuffs)) return false;
            if (target.IsPrisonerOfColony) return target.Downed || target.guest.PrisonerIsSecure;
            if (target.IsSlaveOfColony) return true;
            return target.Downed && (target.Faction == null || target.Faction == Faction.OfPlayer || target.HostileTo(Faction.OfPlayer));
        }

        public static bool CanTakeOff(Pawn target)
        {
            return On(target) != null && (target.Downed || target.Faction == Faction.OfPlayer || target.IsPrisonerOfColony);
        }

        public static void TakeOff(Pawn target)
        {
            var handcuffs = On(target);
            if (handcuffs != null) target.apparel.TryDrop(handcuffs, out _, target.PositionHeld, forbid: false);
        }

        private bool CanBreak(Pawn wearer)
        {
            return !wearer.Dead && !wearer.Downed && wearer.Awake() && Ryuo.CanUse(wearer, BreakStaminaShare);
        }

        public bool TryBreak()
        {
            var wearer = Wearer;
            if (wearer == null || !CanBreak(wearer) || !Ryuo.TryUse(wearer, BreakStaminaShare)) return false;

            Destroy();
            if (wearer.Spawned)
            {
                MoteMaker.ThrowText(wearer.DrawPos, wearer.Map, "Ryuo!", Color.white);
                for (var i = 0; i < 4; i++) FleckMaker.ThrowMicroSparks(wearer.DrawPos, wearer.Map);
                SoundDefOf.MetalHitImportant.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
            }

            Messages.Message($"{wearer.LabelShort} used Ryuo to destroy the Kairoseki handcuffs!", wearer,
                wearer.IsColonist && !wearer.IsSlave ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.ThreatSmall);
            return true;
        }

        public override IEnumerable<Gizmo> GetWornGizmos()
        {
            foreach (var gizmo in base.GetWornGizmos()) yield return gizmo;

            var wearer = Wearer;
            if (wearer == null || !wearer.IsColonistPlayerControlled || wearer.IsSlave || !Ryuo.IsKnownBy(wearer)) yield break;

            var command = new Command_Action
            {
                defaultLabel = "Break the handcuffs",
                defaultDesc = "Send Haki into the Kairoseki handcuffs with Ryuo and destroy them from the inside.\n\n"
                              + $"Stamina cost: {BreakStaminaShare.ToStringPercent()} of the maximum",
                icon = def.uiIcon,
                action = () => TryBreak()
            };
            if (!CanBreak(wearer)) command.Disable("Not enough Haki stamina, or not awake");
            yield return command;
        }

        public override float GetSpecialApparelScoreOffset()
        {
            return NeverByChoice;
        }

        public override void Notify_Equipped(Pawn pawn)
        {
            base.Notify_Equipped(pawn);
            if (!pawn.health.hediffSet.HasHediff(ArmoryDefOf.RimPieceHandcuffed)) pawn.health.AddHediff(ArmoryDefOf.RimPieceHandcuffed);
        }

        public override void Notify_Unequipped(Pawn pawn)
        {
            base.Notify_Unequipped(pawn);
            var hediff = pawn.health.hediffSet.GetFirstHediffOfDef(ArmoryDefOf.RimPieceHandcuffed);
            if (hediff != null) pawn.health.RemoveHediff(hediff);
        }
    }
}

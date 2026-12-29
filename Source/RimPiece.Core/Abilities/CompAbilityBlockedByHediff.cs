using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimPiece.Core.Abilities
{
    public class CompPropertiesAbilityBlockedByHediff : AbilityCompProperties
    {
        public List<HediffDef> hediffs = new List<HediffDef>();

        public CompPropertiesAbilityBlockedByHediff()
        {
            compClass = typeof(CompAbilityBlockedByHediff);
        }
    }

    /// <summary>The ability can't be used while the pawn has any of the listed hediffs.</summary>
    public class CompAbilityBlockedByHediff : AbilityComp
    {
        public override bool CanCast => BlockingHediff() == null;

        public override bool GizmoDisabled(out string reason)
        {
            var hediff = BlockingHediff();
            reason = hediff == null ? null : $"Not possible with {hediff.label}";
            return hediff != null;
        }

        private HediffDef BlockingHediff()
        {
            foreach (var hediff in ((CompPropertiesAbilityBlockedByHediff)props).hediffs)
            {
                if (parent.pawn.health.hediffSet.HasHediff(hediff)) return hediff;
            }

            return null;
        }
    }
}

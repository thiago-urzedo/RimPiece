using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Abilities;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    /// <summary>
    /// Switches the pawn to one of its Zoan forms. The pawn is always in exactly one, so changing to a form ends the other.
    /// Without a hediff in its ToggleExtension, it is the human form.
    /// A click starts the change, which takes a moment. The pawn can move and fight meanwhile.
    /// </summary>
    public class AbilityForm : AbilityToggle
    {
        private const float LeastStamina = 10f;
        private const int ChangeTicks = 60;

        // Above 0 while the pawn is changing to this form
        private int _ticksLeft;
        private Effecter _progressBar;

        public AbilityForm(Pawn pawn) : base(pawn)
        {
        }

        public AbilityForm(Pawn pawn, AbilityDef def) : base(pawn, def)
        {
        }

        private bool IsHuman => Settings.hediff == null;

        public override bool Active => IsHuman ? ZoanForms.Of(pawn) == null : base.Active;

        public bool Changing => _ticksLeft > 0;

        public override AcceptanceReport CanCast => Active || WhyNot() == null ? base.CanCast : false;

        public override bool GizmoDisabled(out string reason)
        {
            reason = Active ? null : WhyNot();
            return reason != null || base.GizmoDisabled(out reason);
        }

        private string WhyNot()
        {
            if (IsHuman) return null;
            return ZoanForms.WhyNot(pawn)
                   ?? (FruitUtility.FruitOf(pawn).Stamina.Current < LeastStamina ? $"Not enough fruit stamina: needs {LeastStamina:F0}" : null);
        }

        /// <summary>Starts the change. A second click cancels it, and a click on the current form returns to human.</summary>
        public override void Toggle()
        {
            var form = Active ? HumanForm : this;
            if (form == null) return;

            var wasChanging = form.Changing;

            // Only one change at a time
            foreach (var other in Forms) other.StopChange();
            if (!wasChanging && !form.Active && form.CanCast.Accepted) form._ticksLeft = ChangeTicks;
        }

        private IEnumerable<AbilityForm> Forms => pawn.abilities.abilities.OfType<AbilityForm>();
        private AbilityForm HumanForm => Forms.FirstOrDefault(form => form.IsHuman);

        private void StopChange()
        {
            _ticksLeft = 0;
            _progressBar?.Cleanup();
            _progressBar = null;
        }

        public override void AbilityTick()
        {
            base.AbilityTick();
            if (!Changing) return;

            // Things can happen during the change, such as falling into water
            if (Active || !CanCast.Accepted)
            {
                StopChange();
                return;
            }

            _ticksLeft--;
            if (Changing)
            {
                ShowProgress();
                return;
            }

            StopChange();
            TurnOn();
        }

        private void ShowProgress()
        {
            if (!pawn.Spawned) return;

            _progressBar ??= EffecterDefOf.ProgressBar.Spawn();
            _progressBar.EffectTick(pawn, TargetInfo.Invalid);
            var bar = (_progressBar.children[0] as SubEffecter_ProgressBar)?.mote;
            if (bar == null) return;
            bar.progress = Mathf.Clamp01(1f - (float)_ticksLeft / ChangeTicks);
            bar.offsetZ = -0.5f;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _ticksLeft, "ticksLeft");
        }

        public override void TurnOn()
        {
            if (Active || !CanCast.Accepted) return;

            ZoanForms.TurnHuman(pawn);
            if (!IsHuman) base.TurnOn();
        }

        public override void TurnOff()
        {
            if (!IsHuman) base.TurnOff();
        }
    }
}

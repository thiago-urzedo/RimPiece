using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Abilities;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public class AbilityForm : AbilityToggle
    {
        private const float LeastStamina = 10f;
        private const int ChangeTicks = 60;

        private int _ticksLeft;
        private Effecter _progressBar;

        public AbilityForm(Pawn pawn) : base(pawn)
        {
        }

        public AbilityForm(Pawn pawn, AbilityDef def) : base(pawn, def)
        {
        }

        public HediffDef Form => Settings.hediff;
        public ZoanFormExtension Extension => Form?.GetModExtension<ZoanFormExtension>();

        private bool IsHuman => Form == null;

        public override bool Active => IsHuman ? ZoanForms.Of(pawn) == null : base.Active;

        private bool IsAwakened => Extension?.awakened == true;

        public override string Tooltip => IsAwakened ? base.Tooltip + "\n\n" + ZoanBerserk.Describe(pawn) : base.Tooltip;

        public bool Changing => _ticksLeft > 0;

        public override AcceptanceReport CanCast => Active || WhyNot() == null ? base.CanCast : false;

        public override bool GizmoDisabled(out string reason)
        {
            reason = Active && !ZoanBerserk.Active(pawn) ? null : WhyNot();
            return reason != null || base.GizmoDisabled(out reason);
        }

        private string WhyNot()
        {
            if (ZoanBerserk.Active(pawn)) return "The beast is in control";
            if (IsHuman) return null;
            return ZoanForms.WhyNot(pawn)
                   ?? (FruitUtility.FruitOf(pawn).Stamina.Current < LeastStamina ? $"Not enough fruit stamina: needs {LeastStamina:F0}" : null);
        }

        public override void Toggle()
        {
            if (ZoanBerserk.Active(pawn)) return;

            var form = Active ? HumanForm : this;
            if (form == null) return;

            var wasChanging = form.Changing;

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
            if (IsHuman) return;

            base.TurnOn();
            if (IsAwakened && Active) ZoanBerserk.OnAwakened(pawn);
        }

        public override void TurnOff()
        {
            if (!IsHuman) base.TurnOff();
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public class HediffZoanForm : HediffWithComps
    {
        private const int Second = 60;
        private const float RisenBloodLoss = 0.3f;
        private const float RiseHealStep = 5f;

        private static readonly Dictionary<(HediffDef, int, bool), HediffStage> Stages = new Dictionary<(HediffDef, int, bool), HediffStage>();

        private BodyTypeDef _humanBody;
        private Thing _weapon;
        private bool _over;
        private bool _exhausted;
        private bool _painless;
        private bool _justDowned;
        private int _riseTicks;

        public ZoanFormExtension Form => def.GetModExtension<ZoanFormExtension>();
        public Thing StowedWeapon => _weapon;
        private GeneDevilFruit Fruit => FruitUtility.FruitOf(pawn);

        public override bool ShouldRemove => _over || base.ShouldRemove;

        public override HediffStage CurStage
        {
            get
            {
                var level = Fruit?.Level ?? 0;
                var key = (def, level, _painless);
                if (!Stages.TryGetValue(key, out var stage)) Stages[key] = stage = BuildStage(Form, level, _painless);
                return stage;
            }
        }

        private static HediffStage BuildStage(ZoanFormExtension form, int level, bool painless)
        {
            return new HediffStage
            {
                painFactor = painless ? 0f : 1f,
                statFactors = Grow(form.factors, form, level),
                statOffsets = Grow(form.offsets, form, level)
            };
        }

        private static List<StatModifier> Grow(List<FormStat> stats, ZoanFormExtension form, int level)
        {
            var levels = Mathf.Max(0, level - form.fromLevel);
            return stats.Select(entry => new StatModifier { stat = entry.stat, value = entry.value + entry.perLevel * levels }).ToList();
        }

        public override void PostAdd(DamageInfo? dinfo)
        {
            base.PostAdd(dinfo);
            ChangeBody();
            if (Form.beast) StowWeapon();
            pawn.stances?.CancelBusyStanceSoft();
            UpdateLooks();
        }

        public override void PostRemoved()
        {
            base.PostRemoved();
            RestoreBody();
            if (!pawn.Dead)
            {
                TakeWeaponBack();
                if (_exhausted && Form.afterEffect != null) pawn.health.AddHediff(Form.afterEffect);
            }

            UpdateLooks();
        }

        // The dead turn human again. The hediff itself stays, because the game is still going through the list.
        public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
        {
            base.Notify_PawnDied(dinfo, culprit);
            RestoreBody();
            _over = true;
            UpdateLooks();
        }

        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            if (pawn.Dead || _over || Rising(delta)) return;

            if (!pawn.IsHashIntervalTick(Second, delta)) return;

            var why = ZoanForms.WhyNot(pawn);
            if (why == null && !Fruit.Stamina.TrySpend(Form.staminaPerSecond))
            {
                why = "Out of fruit stamina";
                _exhausted = true;
            }

            if (why != null)
            {
                _over = true;
                if (pawn.Spawned) MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, why, Color.white);
                return;
            }

            if (Form.healPerSecond > 0f && Fruit.Level >= Form.healFromLevel) HealWounds(Form.healPerSecond);
        }

        // The game is going through the hediffs when it calls this, so the rest waits for the next tick
        public override void Notify_Downed()
        {
            base.Notify_Downed();
            _justDowned = Form.awakened;
            _riseTicks = 0;
        }

        private bool Rising(int delta)
        {
            if (!pawn.Downed)
            {
                _justDowned = false;
                _riseTicks = 0;
                return false;
            }

            if (_justDowned)
            {
                _justDowned = false;
                if (ZoanBerserk.RollRise(pawn)) _riseTicks = ZoanBerserk.RiseTicks;
            }

            if (_riseTicks <= 0) return false;

            _riseTicks -= delta;
            if (_riseTicks <= 0) ZoanBerserk.Rise(pawn, this);
            return true;
        }

        public bool CloseWoundsToStand()
        {
            _painless = true;
            pawn.health.Notify_HediffChanged(this);

            var bloodLoss = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
            if (pawn.Downed && bloodLoss != null) bloodLoss.Severity = Mathf.Min(bloodLoss.Severity, RisenBloodLoss);

            while (pawn.Downed && pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>().Any(wound => !wound.IsPermanent())) HealWounds(RiseHealStep);

            if (!pawn.Downed) return true;
            FeelPainAgain();
            return false;
        }

        public void FeelPainAgain()
        {
            if (!_painless) return;
            _painless = false;
            pawn.health.Notify_HediffChanged(this);
        }

        private void HealWounds(float amount)
        {
            foreach (var wound in pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>().Where(wound => !wound.IsPermanent())
                         .OrderByDescending(wound => wound.Severity).ToList())
            {
                var healed = Mathf.Min(amount, wound.Severity);
                wound.Heal(healed);
                amount -= healed;
                if (amount <= 0f) return;
            }
        }

        private void ChangeBody()
        {
            if (Form.bodyType == null || pawn.story == null || !pawn.DevelopmentalStage.Adult()) return;
            _humanBody = pawn.story.bodyType;
            pawn.story.bodyType = Form.bodyType;
        }

        private void RestoreBody()
        {
            if (_humanBody == null) return;
            pawn.story.bodyType = _humanBody;
            _humanBody = null;
        }

        private void StowWeapon()
        {
            var weapon = pawn.equipment?.Primary;
            if (weapon != null && pawn.inventory != null
                               && pawn.equipment.TryTransferEquipmentToContainer(weapon, pawn.inventory.innerContainer)) _weapon = weapon;
        }

        private void TakeWeaponBack()
        {
            if (_weapon is ThingWithComps weapon && pawn.equipment.Primary == null && pawn.inventory.innerContainer.Contains(weapon))
            {
                pawn.inventory.innerContainer.Remove(weapon);
                pawn.equipment.AddEquipment(weapon);
            }

            _weapon = null;
        }

        private void UpdateLooks()
        {
            pawn.Drawer?.renderer?.SetAllGraphicsDirty();
        }

        public override string TipStringExtra
        {
            get
            {
                var form = Form;
                var text = base.TipStringExtra + $"Stamina: {form.staminaPerSecond:0.##} per second";
                if (form.healPerSecond > 0f && Fruit?.Level >= form.healFromLevel) text += $"\nHeals {form.healPerSecond:0.##} damage per second";
                return text;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look(ref _humanBody, "humanBody");
            Scribe_References.Look(ref _weapon, "weapon");
            Scribe_Values.Look(ref _over, "over");
            Scribe_Values.Look(ref _exhausted, "exhausted");
            Scribe_Values.Look(ref _painless, "painless");
            Scribe_Values.Look(ref _justDowned, "justDowned");
            Scribe_Values.Look(ref _riseTicks, "riseTicks");
        }
    }
}

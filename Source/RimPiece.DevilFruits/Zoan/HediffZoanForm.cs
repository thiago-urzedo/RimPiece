using System.Collections.Generic;
using System.Linq;
using RimPiece.DevilFruits.Genes;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    /// <summary>
    /// The pawn is in one of its Zoan forms while it has this. It stays the same pawn: only its looks and stats change.
    /// </summary>
    public class HediffZoanForm : HediffWithComps
    {
        private const int Second = 60;
        private const int FleckInterval = 14;

        private static readonly Dictionary<(HediffDef, int), HediffStage> Stages = new Dictionary<(HediffDef, int), HediffStage>();

        private BodyTypeDef _humanBody;
        private Thing _weapon;
        private bool _over;
        private bool _exhausted;

        public ZoanFormExtension Form => def.GetModExtension<ZoanFormExtension>();
        private GeneDevilFruit Fruit => FruitUtility.FruitOf(pawn);

        public override bool ShouldRemove => _over || base.ShouldRemove;

        public override HediffStage CurStage
        {
            get
            {
                var level = Fruit?.Level ?? 0;
                if (!Stages.TryGetValue((def, level), out var stage)) Stages[(def, level)] = stage = BuildStage(Form, level);
                return stage;
            }
        }

        private static HediffStage BuildStage(ZoanFormExtension form, int level)
        {
            return new HediffStage
            {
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
            if (pawn.Dead || _over) return;

            if (Form.fleck != null && pawn.Spawned && pawn.IsHashIntervalTick(FleckInterval, delta)) ThrowFleck();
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

        private void HealWounds(float amount)
        {
            // The worst wounds first
            foreach (var wound in pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>().Where(wound => !wound.IsPermanent())
                         .OrderByDescending(wound => wound.Severity).ToList())
            {
                var healed = Mathf.Min(amount, wound.Severity);
                wound.Heal(healed);
                amount -= healed;
                if (amount <= 0f) return;
            }
        }

        private void ThrowFleck()
        {
            var position = pawn.DrawPos + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.4f, 0.7f));
            if (!position.ShouldSpawnMotesAt(pawn.Map)) return;

            var fleck = FleckMaker.GetDataStatic(position, pawn.Map, Form.fleck, Rand.Range(0.3f, 0.55f));
            fleck.velocityAngle = Rand.Range(-15f, 15f);
            fleck.velocitySpeed = Rand.Range(0.5f, 0.9f);
            pawn.Map.flecks.CreateFleck(fleck);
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
        }
    }
}

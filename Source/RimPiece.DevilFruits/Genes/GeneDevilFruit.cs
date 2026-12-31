using System.Collections.Generic;
using RimPiece.Core.Energy;
using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Enemies;
using RimPiece.DevilFruits.UI;
using RimPiece.DevilFruits.World;
using RimPiece.DevilFruits.Zoan;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Genes
{
    public class GeneDevilFruit : Gene, IPower
    {
        private const int Second = 60;
        private const float RegenPerSecond = 1f;
        private const int HighestCopyLevel = LevelTrack.MaxLevel - 1;

        private const float DryCurse = 0.1f;
        private const float WaterCurse = 0.5f;
        private const float DeepWaterCurse = 1f;

        private static readonly Color BarColor = new Color(0.14f, 0.27f, 0.74f);

        private readonly LevelTrack _track = new LevelTrack();
        private EnergyPool _stamina;
        private float _savedStamina = -1f;
        private bool _exploding;
        private bool _copy = true;
        private bool _rival;

        public int TimesControlled;
        public int NextRiseTick;
        public int LastFightTick = -999999;

        public LevelTrack Track => _track;
        public int Level => _track.Level;
        public bool IsCopy => _copy;
        public bool IsRival => _rival;
        public ThingDef Item => FruitUtility.ItemOf(def);
        public FruitGeneExtension Fruit => def.GetModExtension<FruitGeneExtension>();

        // Built when first needed, because a gene doesn't know its pawn yet while a save is loading
        public EnergyPool Stamina => _stamina ??= _savedStamina < 0f
            ? new EnergyPool(pawn, FruitDefOf.RimPieceMaxFruit)
            : new EnergyPool(pawn, FruitDefOf.RimPieceMaxFruit, _savedStamina);

        public GeneDevilFruit()
        {
            _track.Highest = HighestCopyLevel;
        }

        public void MakeOriginal()
        {
            _copy = false;
            _track.Highest = LevelTrack.MaxLevel;
        }

        public override void PostAdd()
        {
            base.PostAdd();

            var fruits = FruitUtility.FruitsOf(pawn);
            if (fruits.Count > 1)
            {
                // Surgery or eating is still going on, so the pawn explodes a moment later.
                // The game switches one of two equal genes off, and only the other one ticks: mark them all.
                foreach (var fruit in fruits) fruit._exploding = true;
                return;
            }

            UpdateCurse();
            UpdateAbilities(announce: false);

            if (pawn.Faction != null && pawn.Faction.IsPlayer)
            {
                Messages.Message($"{pawn.LabelShort} gained the {def.label}!", pawn, MessageTypeDefOf.PositiveEvent);
            }
        }

        public override void PostRemove()
        {
            base.PostRemove();

            foreach (var entry in Fruit.abilities) PowerUtility.UpdateAbility(pawn, entry.ability, false, null);
            foreach (var passive in Fruit.passives) UpdatePassive(passive, false);

            var curse = pawn.health.hediffSet.GetFirstHediffOfDef(FruitDefOf.RimPieceCurseOfTheSea);
            if (curse != null && FruitUtility.FruitsOf(pawn).Count == 0) pawn.health.RemoveHediff(curse);
        }

        public override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            if (pawn.Dead || !pawn.IsHashIntervalTick(Second, delta)) return;

            if (!_copy) DevilFruitWorld.Current?.Track(Item, pawn);

            if (_exploding)
            {
                foreach (var fruit in FruitUtility.FruitsOf(pawn)) fruit._exploding = false;
                FruitUtility.Explode(pawn);
                return;
            }

            if (ZoanForms.Of(pawn) == null && Kairoseki.GripOn(pawn) <= 0f) Stamina.Refill(RegenPerSecond);
            UpdateCurse();
            UpdateAbilities(announce: true);
            EnemyFruitUser.Act(pawn, this);
        }

        public void StartAt(int level)
        {
            _track.Set(level, 0f);
            UpdateAbilities(announce: false);
            Stamina.Fill();
        }

        public void BecomeRival(int level)
        {
            _rival = true;
            StartAt(level);
        }

        public void GainXp(float amount)
        {
            if (_rival && EnemyPowers.ActsAlone(pawn)) return;

            var gained = _track.Gain(amount);
            if (gained > 0) OnLevelsGained(gained);
        }

        private void OnLevelsGained(int gained)
        {
            if (pawn.Faction != null && pawn.Faction.IsPlayer)
            {
                for (var level = Level - gained + 1; level <= Level; level++)
                {
                    Messages.Message($"{pawn.LabelShort} reached {Fruit.fruitName} level {level}!", pawn,
                        MessageTypeDefOf.PositiveEvent, historical: false);
                }
            }

            UpdateAbilities(announce: true);
        }

        private void UpdateAbilities(bool announce)
        {
            foreach (var entry in Fruit.abilities)
            {
                PowerUtility.UpdateAbility(pawn, entry.ability, Level >= entry.level,
                    announce ? $"can now use {entry.ability.LabelCap}!" : null);
            }

            foreach (var passive in Fruit.passives) UpdatePassive(passive, Level >= passive.level);
        }

        private void UpdatePassive(FruitPassive passive, bool unlocked)
        {
            if (passive.hediff == null) return;

            var hediff = pawn.health.hediffSet.GetFirstHediffOfDef(passive.hediff);
            if (unlocked && hediff == null) pawn.health.AddHediff(passive.hediff);
            else if (!unlocked && hediff != null) pawn.health.RemoveHediff(hediff);
        }

        private void UpdateCurse()
        {
            var curse = pawn.health.hediffSet.GetFirstHediffOfDef(FruitDefOf.RimPieceCurseOfTheSea)
                        ?? pawn.health.AddHediff(FruitDefOf.RimPieceCurseOfTheSea);

            var severity = DryCurse;
            if (FruitUtility.InDeepWater(pawn)) severity = DeepWaterCurse;
            else if (FruitUtility.InWater(pawn)) severity = WaterCurse;

            if (!Mathf.Approximately(curse.Severity, severity)) curse.Severity = severity;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            if (!DebugSettings.godMode || !Active) yield break;

            yield return DevButton("Fill fruit stamina", () => Stamina.Fill());
            yield return DevButton("Empty fruit stamina", () => Stamina.Empty());
            yield return DevButton("+100 fruit XP", () => AddXpDirectly(100f));
            yield return DevButton("+1000 fruit XP", () => AddXpDirectly(1000f));
            yield return DevButton("Reset fruit level", () => _track.Set(0, 0f));
            if (ZoanForms.Of(pawn)?.Form.awakened != true) yield break;

            yield return DevButton("Go berserk", () => ZoanBerserk.Start(pawn, null));
        }

        private void AddXpDirectly(float amount)
        {
            var gained = _track.Add(amount);
            if (gained > 0) OnLevelsGained(gained);
        }

        private static Command_Action DevButton(string label, System.Action action)
        {
            return new Command_Action { defaultLabel = "[DEV] " + label, icon = TexCommand.Attack, action = action };
        }

        public override void ExposeData()
        {
            base.ExposeData();
            _track.Expose("fruitLevel", "fruitXp");

            if (Scribe.mode == LoadSaveMode.Saving && _stamina != null) _savedStamina = _stamina.Current;
            Scribe_Values.Look(ref _savedStamina, "fruitStamina", -1f);
            Scribe_Values.Look(ref _exploding, "exploding", false);
            Scribe_Values.Look(ref TimesControlled, "timesControlled");
            Scribe_Values.Look(ref NextRiseTick, "nextRiseTick");
            Scribe_Values.Look(ref _copy, "copy", false);
            Scribe_Values.Look(ref _rival, "rival", false);
            if (Scribe.mode == LoadSaveMode.LoadingVars) _track.Highest = _copy ? HighestCopyLevel : LevelTrack.MaxLevel;
        }

        public bool HasPower => Active;
        public int PowerOrder => 10;
        public string PowerLabel => "RimPieceFruit".Translate();
        public EnergyPool PowerEnergy => Stamina;
        public Color PowerBarColor => BarColor;
        public string PowerBarTooltip => "RimPieceFruitStaminaDesc".Translate();
        public float PowerPageHeight => FruitPage.HeightFor(this);

        public void DrawPowerPage(Rect rect)
        {
            FruitPage.Draw(rect, this);
        }
    }
}

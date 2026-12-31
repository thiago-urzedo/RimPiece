using Verse;
using RimWorld;
using UnityEngine;
using System.Collections.Generic;
using RimPiece.Core.Powers;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki: ThingComp
    {
        private const int MaxLevel = LevelTrack.MaxLevel;

        private const int TrainingCooldownTicks = 420000;
        private const float LessonXpPerLevelAhead = 800f;
        private const int MaxLevelsPerLesson = 2;

        private const float ConquerorChance = 0.003f;
        private const int FullSelfControlLevel = 30;
        
        private readonly LevelTrack _armament = new LevelTrack();
        private readonly LevelTrack _observation = new LevelTrack();
        private bool _levelsInitialized = false;
        private int _lastTrainingTick = -999999;
        
        private static TraitDef _hakiUserTraitDef;
        private static TraitDef HakiUserTrait
        {
            get
            {
                if (_hakiUserTraitDef == null)
                {
                    _hakiUserTraitDef = TraitDef.Named("RimPieceHakiUser");
                }

                return _hakiUserTraitDef;
            }
        }
        
        private static GeneDef _conqGeneDef;
        internal static GeneDef ConqGeneDef
        {
            get
            {
                if (_conqGeneDef == null)
                {
                    _conqGeneDef = DefDatabase<GeneDef>.GetNamed("RimPieceConquerorsGene");
                }
                return _conqGeneDef;
            }
        }

        public LevelTrack Armament => _armament;
        public LevelTrack Observation => _observation;
        public int ArmamentLevel => _armament.Level;
        public float ArmamentXp => _armament.Xp;
        public float ArmamentMaxXp => _armament.MaxXp;
        public int ObservationLevel => _observation.Level;
        public float ObservationXp => _observation.Xp;
        public float ObservationMaxXp => _observation.MaxXp;

        public bool IsHakiUser => parent is Pawn p && p.story != null && p.story.traits.HasTrait(HakiUserTrait);
        public bool IsConqueror => parent is Pawn p && p.genes != null && p.genes.HasActiveGene(ConqGeneDef);

        public static float SelfControlOf(Pawn pawn)
        {
            var haki = pawn.TryGetComp<CompHaki>();
            return haki?.IsHakiUser == true ? Mathf.Clamp01((float)(haki.ArmamentLevel + haki.ObservationLevel) / FullSelfControlLevel) : 0f;
        }

        public int GetMaxLevel()
        {
            return MaxLevel;
        }

        public void GainArmamentXp(float rawInput)
        {
            if (IsEnemyRival) return;
            AnnounceLevels("Armament", _armament, _armament.Gain(rawInput));
        }

        private void AddArmamentXp(float amount)
        {
            AnnounceLevels("Armament", _armament, _armament.Add(amount));
        }

        public void GainObservationXp(float rawInput)
        {
            if (IsEnemyRival) return;
            AnnounceLevels("Observation", _observation, _observation.Gain(rawInput));
        }

        private void AddObservationXp(float amount)
        {
            AnnounceLevels("Observation", _observation, _observation.Add(amount));
        }

        private void AnnounceLevels(string haki, LevelTrack track, int gained)
        {
            if (gained <= 0 || !(parent is Pawn p) || p.Faction == null || !p.Faction.IsPlayer) return;

            for (var level = track.Level - gained + 1; level <= track.Level; level++)
            {
                Messages.Message($"{p.LabelShort} reached {haki} Haki level {level}!", p, MessageTypeDefOf.PositiveEvent,
                    historical: false);
            }
        }

        public void LearnFrom(CompHaki teacher)
        {
            AddArmamentXp(LessonXp(ArmamentLevel, ArmamentXp, teacher.ArmamentLevel));
            AddObservationXp(LessonXp(ObservationLevel, ObservationXp, teacher.ObservationLevel));
        }

        private static float LessonXp(int level, float xp, int teacherLevel)
        {
            var ahead = teacherLevel - level;
            if (ahead <= 0) return 0f;

            var limit = -xp;
            for (var i = 0; i < Mathf.Min(ahead, MaxLevelsPerLesson); i++) limit += LevelTrack.XpToNextLevel(level + i);

            // The small extra keeps rounding from leaving the student just short of the level
            return Mathf.Min(ahead * LessonXpPerLevelAhead, limit + 0.01f);
        }

        public bool CanTrainOthers()
        {
            if (ArmamentLevel < 16 && ObservationLevel < 16) return false;
            return (Find.TickManager.TicksGame - _lastTrainingTick) >= TrainingCooldownTicks;
        }

        public int TicksUntilNextTrain()
        {
            return TrainingCooldownTicks - (Find.TickManager.TicksGame - _lastTrainingTick);
        }

        public void Notify_TrainingCompleted()
        {
            _lastTrainingTick = Find.TickManager.TicksGame;
        }
        
        private void InitializeHakiData(Pawn p)
        {
            if (p == null || p.story == null) return;
            
            _levelsInitialized = true;

            if (p.genes != null)
            {
                if (!p.genes.HasActiveGene(ConqGeneDef) && Rand.Chance(ConquerorChance)) p.genes.AddGene(ConqGeneDef, xenogene: false);
            }

            if (IsConqueror)
            {
                if (!IsHakiUser)
                {
                    p.story.traits.GainTrait(new Trait(TraitDef.Named("RimPieceHakiUser")));
                }
            }

            if (IsHakiUser && !p.DevelopmentalStage.Baby())
            {
                var power = p.kindDef.combatPower;
                
                var armamentPotentialLevel = Mathf.RoundToInt(power / 15f);
                armamentPotentialLevel += Rand.Range(-3, 3);
                armamentPotentialLevel = Mathf.Clamp(armamentPotentialLevel, 0, MaxLevel);
                
                var observationPotentialLevel = Mathf.RoundToInt(power / 15f);
                observationPotentialLevel += Rand.Range(-3, 3);
                observationPotentialLevel = Mathf.Clamp(observationPotentialLevel, 0, MaxLevel);

                _armament.Set(armamentPotentialLevel, Rand.Range(0, LevelTrack.XpToNextLevel(armamentPotentialLevel)));
                _observation.Set(observationPotentialLevel, Rand.Range(0, LevelTrack.XpToNextLevel(observationPotentialLevel)));
            }
        }
        
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            
            if (parent is Pawn p)
            {
                if (!respawningAfterLoad && !_levelsInitialized && p.Spawned) 
                {
                    InitializeHakiData(p);
                }
            }
        }
        
        public override void CompTick()
        {
            base.CompTick();

            // 1 second = 60 ticks
            if (parent is Pawn p && p.Spawned && p.IsHashIntervalTick(60))
            {
                if (_awakening) FinishAwakening(p);
                if (_outburst) FinishOutburst(p);

                UpdateInfoHediffs(p);
                UpdateAbilities(p);

                if (IsHakiUser)
                {
                    ManageEnergy(p);
                    UpdateEnemyPowers(p);
                    
                    SensePresences(p);

                    // Gain little observation xp every second of combat, if engaging an enemy
                    // TODO - review this in the future
                    if (Awareness > 0f)
                    {
                        GainXpFromThreat(1f, p.TargetCurrentlyAimingAt.Thing);
                    }
                    
                    // Gain little observation xp every second of meditation or hunting
                    if (p.CurJob != null && (p.CurJob.def == JobDefOf.Meditate || p.CurJob.def == JobDefOf.Hunt) && !p.pather.Moving)
                    {
                        GainObservationXp(1f);
                    }
                }
            }
        }
        
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (var g in base.CompGetGizmosExtra()) yield return g;

            if (DebugSettings.godMode && IsHakiUser)
            {
                yield return new Command_Action
                {
                    defaultLabel = "[DEV] Fill stamina",
                    icon = TexCommand.Attack,
                    action = () => Stamina.Fill()
                };

                yield return new Command_Action
                {
                    defaultLabel = "[DEV] Empty stamina",
                    icon = TexCommand.Attack,
                    action = () => Stamina.Empty()
                };

                yield return new Command_Action
                {
                    defaultLabel = "[DEV] +100 Armament XP",
                    defaultDesc = "Instantly adds 100 XP to Armament Haki.",
                    icon = TexCommand.Attack,
                    action = () => 
                    {
                        AddArmamentXp(100f); 
                    }
                };
                
                yield return new Command_Action
                {
                    defaultLabel = "[DEV] +1000 Armament XP",
                    defaultDesc = "Instantly adds 1000 XP to Armament Haki.",
                    icon = TexCommand.Attack,
                    action = () => 
                    {
                        AddArmamentXp(1000f); 
                    }
                };

                yield return new Command_Action
                {
                    defaultLabel = "[DEV] +100 Observation XP",
                    defaultDesc = "Instantly adds 100 XP to Observation Haki.",
                    icon = TexCommand.Attack, 
                    action = () => 
                    {
                        AddObservationXp(100f);
                    }
                };
                
                yield return new Command_Action
                {
                    defaultLabel = "[DEV] +1000 Observation XP",
                    defaultDesc = "Instantly adds 1000 XP to Observation Haki.",
                    icon = TexCommand.Attack, 
                    action = () => 
                    {
                        AddObservationXp(1000f);
                    }
                };
                
                yield return new Command_Action
                {
                    defaultLabel = "[DEV] Reset signature move",
                    icon = TexCommand.Attack,
                    action = ResetSignature
                };

                yield return new Command_Action
                {
                    defaultLabel = "[DEV] Reset Haki",
                    defaultDesc = "Resets all levels to 0.",
                    icon = TexCommand.Attack,
                    action = () => 
                    {
                        _armament.Set(0, 0f);
                        _observation.Set(0, 0f);
                        Messages.Message("Haki levels reset.", MessageTypeDefOf.TaskCompletion, false);
                    }
                };
            }
        }
        
        public override void PostExposeData()
        {
            base.PostExposeData();
            _armament.Expose("armamentLevel", "armamentXP");
            _observation.Expose("observationLevel", "observationXP");
            Scribe_Values.Look(ref _levelsInitialized, "levelsInitialized", false);
            Scribe_Values.Look(ref _lastTrainingTick, "lastTrainingTick", -999999);
            ExposeStamina();
            ExposeAwakening();
            ExposeConqueror();
            ExposeRival();
        }
    }
}
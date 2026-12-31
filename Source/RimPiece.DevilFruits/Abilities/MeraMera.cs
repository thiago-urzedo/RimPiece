using System.Collections.Generic;
using System.Linq;
using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Effects;
using RimPiece.DevilFruits.Hediffs;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    public static class MeraMera
    {
        private const float DamagePerLevel = 0.06f;

        public static int DamageAt(float baseDamage, int level)
        {
            return Mathf.RoundToInt(baseDamage * (1f + level * DamagePerLevel));
        }

        public static Vector3 StepsAlong(Vector3 direction)
        {
            return direction / Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.z));
        }

        public static IntVec3 StepFrom(IntVec3 origin, Vector3 step, int count)
        {
            return origin + new IntVec3(Mathf.RoundToInt(step.x * count), 0, Mathf.RoundToInt(step.z * count));
        }
    }

    public class CompPropertiesAbilityFire : CompPropertiesAbilityFruit
    {
        public float damage;
        public float armorPenetration;
        public float fireChance;
        public float shake = 1f;
    }

    public abstract class CompAbilityFireArea : CompAbilityFruit
    {
        protected CompPropertiesAbilityFire FireProps => (CompPropertiesAbilityFire)props;

        protected abstract List<IntVec3> CellsFor(IntVec3 target);

        protected virtual IntVec3 OriginFor(IntVec3 target) => User.Position;

        protected virtual float TilesPerTick => 0.4f;
        protected virtual bool HasOwnVisuals => false;

        protected virtual void ShowVisuals(IntVec3 target, List<IntVec3> cells)
        {
        }

        protected virtual int LeastFoesForEnemy => 1;

        public override float WorthForEnemy(Pawn foe)
        {
            var foes = 0;
            foreach (var pawn in CellsFor(foe.Position).SelectMany(cell => cell.GetThingList(User.Map)).OfType<Pawn>().Distinct())
            {
                if (pawn == User) continue;
                if (pawn.HostileTo(User)) foes += pawn.Downed ? 0 : 1;
                else if (pawn.Faction != null) return 0f;
            }

            return foes < LeastFoesForEnemy ? 0f : foes * FireProps.damage;
        }

        protected override float Use(LocalTargetInfo target)
        {
            var map = User.Map;
            var cells = CellsFor(target.Cell);
            if (cells.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            var xp = cells.SelectMany(cell => cell.GetThingList(map)).OfType<Pawn>().Distinct()
                .Sum(pawn => FruitUtility.XpFor(User, pawn));

            var origin = OriginFor(target.Cell);
            ShowVisuals(target.Cell, cells);
            Strike(origin, cells);
            return Mathf.Min(xp, 100f);
        }

        protected virtual void Strike(IntVec3 origin, List<IntVec3> cells)
        {
            MakeBlast().Explode(origin, User.Map, cells);
        }

        protected FireBlast MakeBlast()
        {
            return new FireBlast
            {
                user = User,
                damage = MeraMera.DamageAt(FireProps.damage, Fruit.Level),
                armorPenetration = FireProps.armorPenetration,
                fireChance = FireProps.fireChance,
                shake = FireProps.shake,
                tilesPerTick = TilesPerTick,
                ownEffects = HasOwnVisuals
            };
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            GenDraw.DrawFieldEdges(CellsFor(target.Cell));
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nDamage: {MeraMera.DamageAt(FireProps.damage, Fruit?.Level ?? 0)}";
        }
    }

    public abstract class CompAbilityFireShot : CompAbilityFireArea
    {
        private const int GatherInterval = 2;

        protected int Level => Fruit?.Level ?? 0;
        protected float Range => User.GetStatValue(parent.def.verbProperties.rangeStat);
        protected override bool HasOwnVisuals => true;

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Casting || !User.Spawned || Find.TickManager.TicksGame % GatherInterval != 0) return;

            var verb = parent.verb;
            var angle = (verb.CurrentTarget.CenterVector3 - User.DrawPos).AngleFlat();
            var progress = 1f - Mathf.Clamp01(verb.WarmupTicksLeft / (float)verb.verbProps.warmupTime.SecondsToTicks());
            Gather(angle, progress);
        }

        protected virtual void Gather(float angle, float progress)
        {
            FireEffects.Gather(User.DrawPos + FireEffects.Offset(angle, 0.45f), User.Map, progress, Level);
        }

        protected Vector3 DirectionTo(IntVec3 target) => (target - User.Position).ToVector3().normalized;

        protected static float Grow(FloatRange range, int level, int unlockLevel = 0)
        {
            return range.LerpThroughRange(Mathf.InverseLerp(unlockLevel, LevelTrack.MaxLevel, level));
        }
    }

    public class CompAbilityFireFist : CompAbilityFireShot
    {
        private static readonly FloatRange HalfWidthByLevel = new FloatRange(1.5f, 2.5f);
        private static readonly FloatRange BurstRadiusByLevel = new FloatRange(1.9f, 3.9f);

        protected override float TilesPerTick => 0.34f;

        public static float HalfWidthAt(int level) => Grow(HalfWidthByLevel, level);
        public static float BurstRadiusAt(int level) => Grow(BurstRadiusByLevel, level);

        protected override void ShowVisuals(IntVec3 target, List<IntVec3> cells)
        {
            var path = PathTo(target);
            if (path.Count == 0) return;

            var direction = DirectionTo(target);
            var distance = FirePath.LastOpenCell(User.Position, direction, path, User.Map).DistanceTo(User.Position);
            FireShot.Make<FlyingFireFist>(FruitDefOf.RimPieceFlyingFireFist, direction.AngleFlat(), distance, TilesPerTick, Level)
                .Launch(User.Position, User.Map, User);
        }

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            var path = PathTo(target);
            if (path.Count == 0) return path;

            var map = User.Map;
            var center = FirePath.LastOpenCell(User.Position, DirectionTo(target), path, map);
            var burst = GenRadial.RadialCellsAround(center, BurstRadiusAt(Level), true)
                .Where(cell => cell.InBounds(map) && cell != User.Position && GenSight.LineOfSight(center, cell, map, skipFirstCell: true));
            return path.Union(burst).ToList();
        }

        private List<IntVec3> PathTo(IntVec3 target)
        {
            if (target == User.Position) return new List<IntVec3>();

            var halfWidth = HalfWidthAt(Level);
            return FirePath.Cells(User.Position, DirectionTo(target), Range, along => Mathf.Min(halfWidth, 0.5f + along * 0.3f), User.Map);
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nRange: {Range:0} tiles\nWidth: {HalfWidthAt(Level) * 2f:0.#} tiles\nExplosion radius: {BurstRadiusAt(Level):0.#} tiles";
        }
    }

    public class CompAbilityJujika : CompAbilityFireShot
    {
        private const float PathHalfWidth = 0.6f;
        private const int UnlockLevel = 12;

        private static readonly FloatRange HalfWidthByLevel = new FloatRange(0.6f, 1.5f);
        private static readonly FloatRange ArmLengthByLevel = new FloatRange(3f, 6f);

        protected override float TilesPerTick => 0.45f;

        public static float HalfWidthAt(int level) => Grow(HalfWidthByLevel, level, UnlockLevel);
        public static float ArmLengthAt(int level) => Grow(ArmLengthByLevel, level, UnlockLevel);

        protected override void Gather(float angle, float progress)
        {
            base.Gather(angle, progress);
            FireEffects.GatherCross(User.DrawPos + FireEffects.Offset(angle, 0.6f), User.Map, angle, progress);
        }

        protected override void ShowVisuals(IntVec3 target, List<IntVec3> cells)
        {
            var center = CenterFor(target, PathTo(target));
            var angle = DirectionTo(target).AngleFlat();
            var cross = FireShot.Make<FlyingFireCross>(FruitDefOf.RimPieceFlyingFireCross, angle, center.DistanceTo(User.Position), TilesPerTick, Level);
            for (var arm = 0; arm < 4; arm++)
            {
                var direction = FireEffects.Offset(angle + arm * 90f, 1f);
                var end = FirePath.LastOpenCell(center, direction, ArmCells(center, direction), User.Map);
                cross.armLengths.Add(end.DistanceTo(center) + 0.5f);
            }

            cross.Launch(User.Position, User.Map, User);
        }

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            var cells = PathTo(target);
            if (cells.Count == 0) return cells;

            var center = CenterFor(target, cells);
            var angle = DirectionTo(target).AngleFlat();
            var cross = Enumerable.Range(0, 4).SelectMany(arm => ArmCells(center, FireEffects.Offset(angle + arm * 90f, 1f)));
            return cells.Union(cross).Where(cell => cell != User.Position).ToList();
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nRange: {Range:0} tiles\nCross: arms {ArmLengthAt(Level):0.#} tiles long and {HalfWidthAt(Level) * 2f:0.#} wide";
        }

        private List<IntVec3> PathTo(IntVec3 target)
        {
            if (target == User.Position) return new List<IntVec3>();

            return FirePath.Cells(User.Position, DirectionTo(target), target.DistanceTo(User.Position) + 0.1f, _ => PathHalfWidth, User.Map);
        }

        private IntVec3 CenterFor(IntVec3 target, List<IntVec3> path)
        {
            return FirePath.LastOpenCell(User.Position, DirectionTo(target), path, User.Map);
        }

        private List<IntVec3> ArmCells(IntVec3 center, Vector3 direction)
        {
            var halfWidth = HalfWidthAt(Level);
            var length = ArmLengthAt(Level);
            var reach = Mathf.Sqrt(length * length + halfWidth * halfWidth);
            return FirePath.Cells(center, direction, reach, along => along <= length + 0.1f ? halfWidth : -1f, User.Map);
        }
    }

    public class CompAbilityFlameEmperor : CompAbilityFireShot
    {
        private const float ThrowSpeed = 0.4f;
        private const int UnlockLevel = 15;

        private static readonly FloatRange RadiusByLevel = new FloatRange(5.9f, 8.9f);

        protected override float TilesPerTick => 0.6f;

        public static float RadiusAt(int level) => Grow(RadiusByLevel, level, UnlockLevel);
        public static float HeldSizeAt(int level) => RadiusAt(level) * 0.6f;
        public static float HeldHeightAt(int level) => HeldSizeAt(level) * 0.5f + 1f;

        public static List<IntVec3> CellsAround(IntVec3 center, float radius, Map map)
        {
            return GenRadial.RadialCellsAround(center, radius, true)
                .Where(cell => cell.InBounds(map) && GenSight.LineOfSight(center, cell, map, skipFirstCell: true)).ToList();
        }

        protected override IntVec3 OriginFor(IntVec3 target) => target;

        protected override List<IntVec3> CellsFor(IntVec3 target) => CellsAround(target, RadiusAt(Level), User.Map);

        protected override void Gather(float angle, float progress)
        {
            FireEffects.GatherSun(User.DrawPos, User.Map, HeldHeightAt(Level), HeldSizeAt(Level), progress, Level);
        }

        protected override void Strike(IntVec3 origin, List<IntVec3> cells)
        {
            var offset = (origin - User.Position).ToVector3();
            var sun = FireShot.Make<FlyingFlameEmperor>(FruitDefOf.RimPieceFlyingFlameEmperor, offset.AngleFlat(), offset.magnitude, ThrowSpeed, Level);
            sun.blast = MakeBlast();
            sun.Launch(User.Position, User.Map);
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nRange: {Range:0} tiles\nExplosion radius: {RadiusAt(Level):0.#} tiles";
        }
    }

    public class CompAbilityHibashira : CompAbilityFireArea
    {
        private const int UnlockLevel = 3;

        private static readonly FloatRange RadiusByLevel = new FloatRange(1.5f, 2.9f);

        private int Level => Fruit?.Level ?? 0;
        protected override int LeastFoesForEnemy => 2;
        protected override float TilesPerTick => 0.5f;
        protected override bool HasOwnVisuals => true;

        public static float RadiusAt(int level)
        {
            return RadiusByLevel.LerpThroughRange(Mathf.InverseLerp(UnlockLevel, LevelTrack.MaxLevel, level));
        }

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            return CompAbilityFlameEmperor.CellsAround(User.Position, RadiusAt(Level), User.Map).Where(cell => cell != User.Position).ToList();
        }

        protected override void ShowVisuals(IntVec3 target, List<IntVec3> cells)
        {
            GenSpawn.Spawn(FireShot.Make<FirePillar>(FruitDefOf.RimPieceFirePillar, 0f, 0f, 1f, Level), User.Position, User.Map);
        }

        public override void OnGizmoUpdate()
        {
            base.OnGizmoUpdate();
            if (User.Spawned) GenDraw.DrawFieldEdges(CellsFor(User.Position));
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nRadius: {RadiusAt(Level):0.#} tiles";
        }
    }

    public class CompAbilityHotarubi : CompAbilityFruit
    {
        private const float Radius = 4.9f;
        private const float XpFactor = 0.2f;
        private const int LeastFoesForEnemy = 2;
        private const float WorthPerFoe = 15f;

        public override float WorthForEnemy(Pawn foe)
        {
            var foes = EnemiesAround(foe.Position).Count(pawn => pawn.HostileTo(User) && HediffFireflies.On(pawn) == null);
            return foes < LeastFoesForEnemy ? 0f : foes * WorthPerFoe;
        }

        protected override float Use(LocalTargetInfo target)
        {
            var enemies = EnemiesAround(target.Cell);
            if (enemies.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            foreach (var enemy in enemies)
            {
                var old = HediffFireflies.On(enemy);
                if (old != null) enemy.health.RemoveHediff(old);

                ((HediffFireflies)enemy.health.AddHediff(FruitDefOf.RimPieceFireflies)).user = User;
            }

            return enemies.Sum(enemy => FruitUtility.XpFor(User, enemy)) * XpFactor;
        }

        private List<Pawn> EnemiesAround(IntVec3 center)
        {
            return GenRadial.RadialDistinctThingsAround(center, User.Map, Radius, true).OfType<Pawn>()
                .Where(pawn => CanFollow(pawn, center)).ToList();
        }

        private bool CanFollow(Pawn pawn, IntVec3 center)
        {
            if (pawn == User || pawn.Dead || pawn.Position.Fogged(pawn.Map) || pawn.IsPsychologicallyInvisible()) return false;
            if (pawn.Faction != null && pawn.Faction == User.Faction) return false;
            return pawn.Position == center || (pawn.HostileTo(User) && !pawn.Downed);
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            if (EnemiesAround(target.Cell).Count > 0) return base.Valid(target, throwMessages);

            if (throwMessages) Messages.Message("No enemies there", User, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            GenDraw.DrawRadiusRing(target.Cell, Radius);
        }
    }

    public class CompPropertiesAbilityHidaruma : CompPropertiesAbilityFruit
    {
        public float damage;
        public float armorPenetration;
        public int hits = 1;
    }

    public class CompAbilityHidaruma : CompAbilityFruit
    {
        private CompPropertiesAbilityHidaruma HidarumaProps => (CompPropertiesAbilityHidaruma)props;

        public override float WorthForEnemy(Pawn foe)
        {
            return Marked().Count * HidarumaProps.damage * HidarumaProps.hits;
        }

        private List<Pawn> Marked()
        {
            return User.Spawned
                ? User.Map.mapPawns.AllPawnsSpawned.Where(pawn => HediffFireflies.On(pawn)?.user == User).ToList()
                : new List<Pawn>();
        }

        public override bool GizmoDisabled(out string reason)
        {
            if (base.GizmoDisabled(out reason)) return true;
            if (Marked().Count == 0) reason = "Needs an enemy with your Hotarubi fireflies around them";
            return reason != null;
        }

        protected override float Use(LocalTargetInfo target)
        {
            var marked = Marked();
            if (marked.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            var xp = marked.Sum(pawn => FruitUtility.XpFor(User, pawn));
            var damage = MeraMera.DamageAt(HidarumaProps.damage, Fruit.Level);
            foreach (var pawn in marked)
            {
                pawn.health.RemoveHediff(HediffFireflies.On(pawn));
                GenSpawn.Spawn(FireShot.Make<FireflyBurst>(FruitDefOf.RimPieceFireflyBurst, 0f, 0f, 1f, Fruit.Level), pawn.Position, pawn.Map);
                for (var i = 0; i < HidarumaProps.hits && !pawn.Dead; i++)
                {
                    pawn.TakeDamage(new DamageInfo(DamageDefOf.Flame, damage, HidarumaProps.armorPenetration, -1f, User));
                }
            }

            return Mathf.Min(xp, 100f);
        }

        public override string ExtraTooltipPart()
        {
            var damage = MeraMera.DamageAt(HidarumaProps.damage, Fruit?.Level ?? 0);
            return $"{base.ExtraTooltipPart()}\nDamage: {HidarumaProps.hits} x {damage}\nEnemies with fireflies: {Marked().Count}";
        }
    }

    public class CompPropertiesAbilityFireGun : CompPropertiesAbilityFruit
    {
        public ThingDef projectile;
    }

    public class CompAbilityFireGun : CompAbilityFruit
    {
        public override float WorthForEnemy(Pawn foe)
        {
            return ((CompPropertiesAbilityFireGun)props).projectile.projectile.GetDamageAmount(null);
        }

        protected override float Use(LocalTargetInfo target)
        {
            if (!Fruit.Stamina.TrySpend(Cost)) return 0f;

            var bullet = (Projectile)GenSpawn.Spawn(((CompPropertiesAbilityFireGun)props).projectile, User.Position, User.Map);
            bullet.Launch(User, User.DrawPos, target, target, ProjectileHitFlags.IntendedTarget, parent.verb.preventFriendlyFire);
            return 0f;
        }

        public override string ExtraTooltipPart()
        {
            var damage = ((CompPropertiesAbilityFireGun)props).projectile.projectile.GetDamageAmount(null);
            return $"{base.ExtraTooltipPart()}\nDamage: {MeraMera.DamageAt(damage, Fruit?.Level ?? 0)}";
        }
    }

    public class FireBullet : Bullet
    {
        private const float XpFactor = 0.4f;

        public override int DamageAmount =>
            MeraMera.DamageAt(base.DamageAmount, FruitUtility.FruitOf(launcher as Pawn)?.Level ?? 0);

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            if (hitThing is Pawn victim && launcher is Pawn user && !blockedByShield)
            {
                FruitUtility.FruitOf(user)?.GainXp(FruitUtility.XpFor(user, victim) * XpFactor);
            }

            base.Impact(hitThing, blockedByShield);
        }
    }

    public class CompAbilityFireWall : CompAbilityFruit
    {
        private const int HalfLength = 3;

        protected override float Use(LocalTargetInfo target)
        {
            var cells = CellsFor(target.Cell);
            if (cells.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            foreach (var cell in cells)
            {
                foreach (var fire in cell.GetThingList(User.Map).OfType<Fire>().Where(fire => fire.parent == null).ToList()) fire.Destroy();

                var flames = (WallFlames)ThingMaker.MakeThing(FruitDefOf.RimPieceWallFlames);
                flames.instigator = User;
                GenSpawn.Spawn(flames, cell, User.Map);
            }

            return 0f;
        }

        private List<IntVec3> CellsFor(IntVec3 target)
        {
            var map = User.Map;
            var direction = (target - User.Position).ToVector3().normalized;
            var across = direction == Vector3.zero ? Vector3.right : new Vector3(-direction.z, 0f, direction.x);

            across = MeraMera.StepsAlong(across);

            var cells = new List<IntVec3>();
            for (var side = -1; side <= 1; side += 2)
            {
                for (var i = side < 0 ? 0 : 1; i <= HalfLength; i++)
                {
                    var cell = MeraMera.StepFrom(target, across, i * side);
                    if (!cell.InBounds(map) || cell.Filled(map)) break;
                    if (!cell.GetTerrain(map).extinguishesFire) cells.Add(cell);
                }
            }

            return cells;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            if (CellsFor(target.Cell).Count > 0) return base.Valid(target, throwMessages);

            if (throwMessages) Messages.Message("Fire can't burn there", User, MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        public override void DrawEffectPreview(LocalTargetInfo target)
        {
            GenDraw.DrawFieldEdges(CellsFor(target.Cell));
        }

        public override string ExtraTooltipPart()
        {
            return $"{base.ExtraTooltipPart()}\nLasts: {WallFlames.Lifetime.TicksToSeconds():F0} seconds";
        }
    }

    public class WallFlames : Fire
    {
        public const int Lifetime = 900;

        private const float Size = 1.2f;
        private const int BurnInterval = 30;
        private const float BurnDamage = 5f;
        private const float XpPerBurn = 2f;
        private const float SpreadChance = 0.04f;

        private int _ticksLeft = Lifetime;

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            if (!respawningAfterLoad) fireSize = Size;
            base.SpawnSetup(map, respawningAfterLoad);
        }

        // Not calling Fire's own, which puts out fires that have nothing to burn
        protected override void TickInterval(int delta)
        {
            _ticksLeft -= delta;
            if (_ticksLeft <= 0)
            {
                Destroy();
                return;
            }

            if (!this.IsHashIntervalTick(BurnInterval, delta)) return;

            if (Rand.Chance(0.3f)) FleckMaker.ThrowFireGlow(DrawPos, Map, fireSize);
            if (Rand.Chance(SpreadChance)) SpreadToNeighbour();
            BurnPawns();
        }

        private void SpreadToNeighbour()
        {
            var cell = Position + GenAdj.AdjacentCells.RandomElement();
            if (cell.InBounds(Map)) FireUtility.TryStartFireIn(cell, Map, 0.3f, instigator);
        }

        private void BurnPawns()
        {
            var user = instigator as Pawn;
            var fruit = FruitUtility.FruitOf(user);
            foreach (var pawn in Position.GetThingList(Map).OfType<Pawn>().ToList())
            {
                if (pawn == user) continue;

                if (fruit != null && FruitUtility.XpFor(user, pawn) > 0f) fruit.GainXp(XpPerBurn);
                pawn.TakeDamage(new DamageInfo(DamageDefOf.Flame, MeraMera.DamageAt(BurnDamage, fruit?.Level ?? 0), 0f, -1f, instigator));
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref _ticksLeft, "ticksLeft", Lifetime);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using RimPiece.DevilFruits.Hediffs;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Abilities
{
    /// <summary>What the abilities of the Mera Mera no Mi share.</summary>
    public static class MeraMera
    {
        private const float DamagePerLevel = 0.03f;

        public static int DamageAt(float baseDamage, int level)
        {
            return Mathf.RoundToInt(baseDamage * (1f + level * DamagePerLevel));
        }

        /// <summary>Stretches a direction to whole steps along its longer axis, so that a line of tiles has no gaps.</summary>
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

    /// <summary>Base for abilities that burn an area.</summary>
    public abstract class CompAbilityFireArea : CompAbilityFruit
    {
        protected CompPropertiesAbilityFire FireProps => (CompPropertiesAbilityFire)props;

        protected abstract List<IntVec3> CellsFor(IntVec3 target);

        /// <summary>Where the fire starts. It reaches the tiles further away a moment later.</summary>
        protected virtual IntVec3 OriginFor(IntVec3 target) => User.Position;

        protected override float Use(LocalTargetInfo target)
        {
            var map = User.Map;
            var cells = CellsFor(target.Cell);
            if (cells.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            // Counted first, because the fire could kill them
            var xp = cells.SelectMany(cell => cell.GetThingList(map)).OfType<Pawn>().Distinct()
                .Sum(pawn => FruitUtility.XpFor(User, pawn));

            GenExplosion.DoExplosion(OriginFor(target.Cell), map, 0f, DamageDefOf.Flame, User, MeraMera.DamageAt(FireProps.damage, Fruit.Level),
                FireProps.armorPenetration, ignoredThings: new List<Thing> { User }, chanceToStartFire: FireProps.fireChance,
                propagationSpeed: 0.6f, screenShakeFactor: FireProps.shake, overrideCells: cells);
            return Mathf.Min(xp, 100f);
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

    /// <summary>A stream of fire from the user, up to three tiles wide. Walls stop it.</summary>
    public class CompAbilityFireFist : CompAbilityFireArea
    {
        private const float HalfWidth = 1.5f;

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            var cells = new List<IntVec3>();
            var origin = User.Position;
            if (target == origin) return cells;

            var map = User.Map;
            var range = parent.def.verbProperties.range;
            var direction = (target - origin).ToVector3().normalized;
            foreach (var cell in GenRadial.RadialCellsAround(origin, range, false))
            {
                if (!cell.InBounds(map)) continue;

                var offset = (cell - origin).ToVector3();
                var along = Vector3.Dot(offset, direction);
                if (along <= 0f) continue;

                // Narrow at the fist, wide further on
                var aside = (offset - direction * along).magnitude;
                if (aside > Mathf.Min(HalfWidth, 0.5f + along * 0.3f)) continue;
                if (GenSight.LineOfSight(origin, cell, map, skipFirstCell: true)) cells.Add(cell);
            }

            return cells;
        }
    }

    /// <summary>A narrow line of fire that opens into a cross at the target. Walls stop it.</summary>
    public class CompAbilityJujika : CompAbilityFireArea
    {
        private const int ArmLength = 3;

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            var cells = new List<IntVec3>();
            var origin = User.Position;
            if (target == origin) return cells;

            var map = User.Map;
            var offset = target - origin;
            var ahead = MeraMera.StepsAlong(offset.ToVector3());
            var distance = Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.z));

            AddLine(cells, origin, ahead, distance + ArmLength, map);
            if (!cells.Contains(target)) return cells;

            var across = new Vector3(-ahead.z, 0f, ahead.x);
            AddLine(cells, target, across, ArmLength, map);
            AddLine(cells, target, -across, ArmLength, map);
            return cells;
        }

        private static void AddLine(List<IntVec3> cells, IntVec3 from, Vector3 step, int length, Map map)
        {
            for (var i = 1; i <= length; i++)
            {
                var cell = MeraMera.StepFrom(from, step, i);
                if (!cell.CanBeSeenOver(map)) return;
                cells.Add(cell);
            }
        }
    }

    /// <summary>A large explosion of fire at the target.</summary>
    public class CompAbilityFlameEmperor : CompAbilityFireArea
    {
        private const float Radius = 5.9f;

        protected override IntVec3 OriginFor(IntVec3 target) => target;

        protected override List<IntVec3> CellsFor(IntVec3 target)
        {
            var map = User.Map;
            return GenRadial.RadialCellsAround(target, Radius, true)
                .Where(cell => cell.InBounds(map) && GenSight.LineOfSight(target, cell, map, skipFirstCell: true)).ToList();
        }
    }

    /// <summary>Sends fireflies to the enemies around the target. They do no harm until Hidaruma.</summary>
    public class CompAbilityHotarubi : CompAbilityFruit
    {
        private const float Radius = 4.9f;
        private const float XpFactor = 0.2f;

        protected override float Use(LocalTargetInfo target)
        {
            var enemies = EnemiesAround(target.Cell);
            if (enemies.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            foreach (var enemy in enemies)
            {
                // Replaced instead of added again, so the time starts over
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

        // Someone who isn't an enemy, such as a wild animal, has to be the target itself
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

    /// <summary>Makes all of the user's fireflies strike at once, wherever they are on the map.</summary>
    public class CompAbilityHidaruma : CompAbilityFruit
    {
        private CompPropertiesAbilityHidaruma HidarumaProps => (CompPropertiesAbilityHidaruma)props;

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

            // Counted first, because the fire could kill them
            var xp = marked.Sum(pawn => FruitUtility.XpFor(User, pawn));
            var damage = MeraMera.DamageAt(HidarumaProps.damage, Fruit.Level);
            foreach (var pawn in marked)
            {
                pawn.health.RemoveHediff(HediffFireflies.On(pawn));
                FleckMaker.Static(pawn.DrawPos, pawn.Map, FleckDefOf.ExplosionFlash, 5f);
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

    /// <summary>Shoots one bullet of fire, which gives the XP when it hits.</summary>
    public class CompAbilityFireGun : CompAbilityFruit
    {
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

    /// <summary>Raises a line of flames across the way to the target.</summary>
    public class CompAbilityFireWall : CompAbilityFruit
    {
        private const int HalfLength = 3;

        protected override float Use(LocalTargetInfo target)
        {
            var cells = CellsFor(target.Cell);
            if (cells.Count == 0 || !Fruit.Stamina.TrySpend(Cost)) return 0f;

            foreach (var cell in cells)
            {
                // Two fires never share a tile
                foreach (var fire in cell.GetThingList(User.Map).OfType<Fire>().Where(fire => fire.parent == null).ToList()) fire.Destroy();

                var flames = (WallFlames)ThingMaker.MakeThing(FruitDefOf.RimPieceWallFlames);
                flames.instigator = User;
                GenSpawn.Spawn(flames, cell, User.Map);
            }

            // The flames give XP when they burn someone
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
                // From the middle outwards, so that a wall in the way ends the line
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

    /// <summary>
    /// One tile of the wall of fire. It is a kind of Fire, so that pawns avoid it and firefoam puts it out,
    /// but it needs nothing to burn and goes out by itself.
    /// </summary>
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

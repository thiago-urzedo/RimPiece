using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimPiece.Armory.SeaStone
{
    public class CompKairosekiRounds : ThingComp
    {
        public bool Loaded;

        public static void AddToWeapons()
        {
            foreach (var weapon in DefDatabase<ThingDef>.AllDefs.Where(CanBeLoaded))
            {
                weapon.comps ??= new List<CompProperties>();
                weapon.comps.Add(new CompProperties(typeof(CompKairosekiRounds)));
            }
        }

        private static bool CanBeLoaded(ThingDef def)
        {
            return def.IsRangedWeapon && !def.destroyOnDrop && typeof(ThingWithComps).IsAssignableFrom(def.thingClass)
                   && def.Verbs.Any(verb => FiresBullets(verb.defaultProjectile?.projectile));
        }

        private static bool FiresBullets(ProjectileProperties projectile)
        {
            return projectile?.damageDef != null && projectile.explosionRadius <= 0f && projectile.damageDef.isRanged
                   && projectile.damageDef.harmsHealth;
        }

        public override string TransformLabel(string label)
        {
            return Loaded ? $"{label} (Kairoseki)" : label;
        }

        public override string CompInspectStringExtra()
        {
            return Loaded ? "Loaded with Kairoseki rounds" : null;
        }

        public override string CompTipStringExtra()
        {
            return CompInspectStringExtra();
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref Loaded, "rimPieceKairosekiRounds");
        }
    }
}

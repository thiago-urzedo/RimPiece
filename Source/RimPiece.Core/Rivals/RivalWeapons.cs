using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Rivals
{
    public static class RivalWeapons
    {
        private const float HighestValue = 1500f;

        private static readonly IntRange MeleeSkill = new IntRange(10, 14);

        // The weight of a weapon is 0 when it doesn't fit the rival
        public static void GiveMelee(Pawn pawn, Func<ThingDef, float> weight)
        {
            var techLevel = (TechLevel)Mathf.Max((int)TechLevel.Medieval, (int)(pawn.Faction?.def.techLevel ?? TechLevel.Medieval));
            if (!DefDatabase<ThingDef>.AllDefs.Where(def => IsFitting(def, techLevel) && weight(def) > 0f)
                    .TryRandomElementByWeight(weight, out var weaponDef)) return;

            var stuff = !weaponDef.MadeFromStuff ? null
                : ThingDefOf.Steel.stuffProps.CanMake(weaponDef) ? ThingDefOf.Steel
                : GenStuff.DefaultStuffFor(weaponDef);
            var weapon = (ThingWithComps)ThingMaker.MakeThing(weaponDef, stuff);
            weapon.TryGetComp<CompQuality>()?.SetQuality(Rand.Bool ? QualityCategory.Good : QualityCategory.Excellent, ArtGenerationContext.Outsider);

            pawn.equipment.DestroyAllEquipment();
            pawn.equipment.AddEquipment(weapon);
        }

        public static void TrainMelee(Pawn pawn)
        {
            var melee = pawn.skills.GetSkill(SkillDefOf.Melee);
            melee.Level = Mathf.Max(melee.Level, MeleeSkill.RandomInRange);
        }

        private static bool IsFitting(ThingDef def, TechLevel techLevel)
        {
            return def.IsMeleeWeapon && typeof(ThingWithComps).IsAssignableFrom(def.thingClass) && def.equipmentType == EquipmentType.Primary
                   && !def.weaponTags.NullOrEmpty() && !def.destroyOnDrop && def.tradeability != Tradeability.None
                   && !def.HasComp(typeof(CompBladelinkWeapon)) && def.techLevel >= TechLevel.Neolithic && def.techLevel <= techLevel
                   && def.BaseMarketValue <= HighestValue;
        }
    }
}

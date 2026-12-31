using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Defs
{
    public enum FruitType
    {
        Paramecia,
        Zoan,
        Logia
    }

    public class FruitAbility
    {
        public AbilityDef ability;
        public int level;
    }

    public class FruitPassive
    {
        public string label;
        public string description;
        public int level;

        public string iconPath;

        public HediffDef hediff;

        private Texture2D _icon;
        public Texture2D Icon => iconPath.NullOrEmpty() ? null : _icon ??= ContentFinder<Texture2D>.Get(iconPath);
    }

    public class FruitGeneExtension : DefModExtension
    {
        public FruitType fruitType;

        public string fruitName;

        public List<FruitAbility> abilities = new List<FruitAbility>();
        public List<FruitPassive> passives = new List<FruitPassive>();

        public List<DamageDef> immuneTo = new List<DamageDef>();

        public FleckDef passThroughFleck;

        public bool rivalsCanHaveIt;
    }

    public class OrdinaryFruitExtension : DefModExtension
    {
    }

    public class FruitItemExtension : DefModExtension
    {
        public GeneDef gene;
    }
}

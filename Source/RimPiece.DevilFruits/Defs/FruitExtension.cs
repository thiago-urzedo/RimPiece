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

    /// <summary>One of a fruit's abilities, and the fruit level that unlocks it.</summary>
    public class FruitAbility
    {
        public AbilityDef ability;
        public int level;
    }

    /// <summary>Something a fruit gives by itself at some level. It only tells the player; the effect is elsewhere.</summary>
    public class FruitPassive
    {
        public string label;
        public string description;
        public int level;

        // Without one, the page shows the icon of the fruit's type
        public string iconPath;

        private Texture2D _icon;
        public Texture2D Icon => iconPath.NullOrEmpty() ? null : _icon ??= ContentFinder<Texture2D>.Get(iconPath);
    }

    /// <summary>On the gene of every Devil Fruit.</summary>
    public class FruitGeneExtension : DefModExtension
    {
        public FruitType fruitType;

        // The fruit's own name, without "Power" behind it
        public string fruitName;

        public List<FruitAbility> abilities = new List<FruitAbility>();
        public List<FruitPassive> passives = new List<FruitPassive>();

        // Damage that never hurts the user, such as fire for a body of fire. The sea takes this away too.
        public List<DamageDef> immuneTo = new List<DamageDef>();

        // Shown where a hit passes through a Logia body
        public FleckDef passThroughFleck;
    }

    /// <summary>On the fruit you eat.</summary>
    public class FruitItemExtension : DefModExtension
    {
        public GeneDef gene;
    }
}

using System.Collections.Generic;
using RimPiece.Core.UI;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.UI
{
    [StaticConstructorOnStartup]
    public static class FruitPage
    {
        private const float LevelHeight = 54f;
        private const float RowHeight = 76f;
        private const float HighestRow = 84f;
        private const float ColumnGap = 12f;
        private const float IconSize = 62f;

        private static readonly Texture2D ParameciaIcon = ContentFinder<Texture2D>.Get("UI/RimPiece/Paramecia");
        private static readonly Texture2D ZoanIcon = ContentFinder<Texture2D>.Get("UI/RimPiece/Zoan");
        private static readonly Texture2D LogiaIcon = ContentFinder<Texture2D>.Get("UI/RimPiece/Logia");
        private static readonly Texture2D LogiaBodyIcon = ContentFinder<Texture2D>.Get("UI/RimPiece/LogiaBody");

        private struct Entry
        {
            public string Label;
            public string Tooltip;
            public Texture Icon;
            public int Level;
            public bool Passive;
        }

        public static float HeightFor(GeneDevilFruit fruit)
        {
            var info = fruit.Fruit;
            var count = info.abilities.Count + info.passives.Count + (info.fruitType == FruitType.Logia ? 1 : 0);
            return LevelHeight + (count + 1) / 2 * RowHeight;
        }

        public static void Draw(Rect rect, GeneDevilFruit fruit)
        {
            DrawLevel(new Rect(rect.x, rect.y, rect.width, LevelHeight), fruit);

            var entries = EntriesOf(fruit);
            var width = (rect.width - ColumnGap) / 2f;
            var height = Mathf.Min((rect.height - LevelHeight) / ((entries.Count + 1) / 2), HighestRow);
            for (var i = 0; i < entries.Count; i++)
            {
                var place = new Rect(rect.x + i % 2 * (width + ColumnGap), rect.y + LevelHeight + i / 2 * height, width, height);
                DrawEntry(place, entries[i], fruit);
            }
        }

        private static void DrawLevel(Rect rect, GeneDevilFruit fruit)
        {
            Poster.Line(rect.x, rect.y, rect.width);
            rect.yMin += 1f;
            Poster.Hover(rect, "Gain XP by using the fruit's abilities. Stronger targets give more, and a use that affects nothing gives none."
                + (fruit.IsCopy
                    ? "\n\nThis power is a copy. It stops at level 19, can never awaken, and is gone when its user dies."
                    : "\n\nThis is the original power, the only one in the world. When its user dies, the Devil Fruit is reborn."));

            var type = fruit.Fruit.fruitType;
            Poster.Progress(new Rect(rect.x + 3f, rect.y + 9f, rect.width - 6f, 34f), fruit.Fruit.fruitName, PosterFont.Medium,
                $"{type}{(fruit.IsCopy ? " copy" : "")}, level {fruit.Level}", fruit.Track, ColorOf(type));
        }

        private static List<Entry> EntriesOf(GeneDevilFruit fruit)
        {
            var info = fruit.Fruit;
            var entries = new List<Entry>();

            if (info.fruitType == FruitType.Logia)
            {
                entries.Add(new Entry { Label = "Logia body", Tooltip = LogiaBody.Describe(fruit), Icon = LogiaBodyIcon, Passive = true });
            }

            foreach (var ability in info.abilities)
            {
                entries.Add(new Entry
                {
                    Label = ability.ability.LabelCap, Tooltip = ability.ability.description, Icon = ability.ability.uiIcon, Level = ability.level
                });
            }

            foreach (var passive in info.passives)
            {
                entries.Add(new Entry
                {
                    Label = passive.label, Tooltip = passive.description, Icon = passive.Icon ?? IconOf(info.fruitType),
                    Level = passive.level, Passive = true
                });
            }

            entries.SortStable((a, b) => a.Level.CompareTo(b.Level));
            return entries;
        }

        private static void DrawEntry(Rect rect, Entry entry, GeneDevilFruit fruit)
        {
            var locked = fruit.Level < entry.Level;
            Poster.Hover(rect.ContractedBy(0f, 2f), entry.Tooltip);

            var size = Mathf.Min(IconSize, rect.height - 8f);
            var icon = new Rect(rect.x + 3f, Mathf.Round(rect.center.y - size / 2f), size, size);
            Poster.Icon(icon, entry.Icon, locked);
            if (locked) Poster.LockOver(icon, entry.Level);

            var text = new Rect(icon.xMax + 11f, Mathf.Round(rect.center.y) - 18f, rect.xMax - icon.xMax - 14f, 18f);
            Poster.Label(text, entry.Label, PosterFont.Medium);
            text.y += 18f;
            Poster.Label(text, locked ? entry.Level > fruit.Track.Highest ? "Original only" : $"Unlocks at level {entry.Level}" : entry.Passive ? "Always on" : "Unlocked", PosterFont.Small, faded: true);
        }

        private static Texture2D IconOf(FruitType type)
        {
            return type == FruitType.Zoan ? ZoanIcon : type == FruitType.Logia ? LogiaIcon : ParameciaIcon;
        }

        private static Color ColorOf(FruitType type)
        {
            return type == FruitType.Zoan ? new Color(0.72f, 0.40f, 0.10f)
                : type == FruitType.Logia ? new Color(0.10f, 0.45f, 0.40f)
                : new Color(0.46f, 0.22f, 0.68f);
        }
    }
}

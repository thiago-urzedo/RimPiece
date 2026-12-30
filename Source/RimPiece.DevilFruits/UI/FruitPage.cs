using RimPiece.Core.Powers;
using RimPiece.DevilFruits.Defs;
using RimPiece.DevilFruits.Genes;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.UI
{
    /// <summary>The Fruit page of the RimPiece tab: the fruit, its level and which abilities it unlocks.</summary>
    public static class FruitPage
    {
        private const float RowHeight = 24f;
        private const float AbilitiesTop = 116f;

        public static Vector2 SizeFor(GeneDevilFruit fruit)
        {
            // 20 is the tab's own margin, above and below
            return new Vector2(300f, Mathf.Max(200f, AbilitiesTop + RowCount(fruit) * RowHeight + 20f));
        }

        private static int RowCount(GeneDevilFruit fruit)
        {
            return fruit.Fruit.abilities.Count + fruit.Fruit.passives.Count + (fruit.Fruit.fruitType == FruitType.Logia ? 1 : 0);
        }

        public static void Draw(Rect rect, GeneDevilFruit fruit)
        {
            var info = fruit.Fruit;

            // Zoan names are long
            Text.Font = GameFont.Medium;
            if (Text.CalcSize(info.fruitName).x > rect.width) Text.Font = GameFont.Small;
            Widgets.Label(new Rect(0f, 0f, rect.width, 30f), info.fruitName);
            Text.Font = GameFont.Small;

            PowerWidgets.LevelBar(new Rect(0f, 55f, rect.width, 24f), $"{info.fruitType} (Lv {fruit.Level})", fruit.Track,
                new Color(0.12f, 0.12f, 0.45f),
                "Gain XP by using the fruit's abilities. Stronger targets give more, and a use that affects nothing gives none.");

            Widgets.Label(new Rect(0f, AbilitiesTop - RowHeight, rect.width, RowHeight), "Abilities");

            var top = AbilitiesTop;
            if (info.fruitType == FruitType.Logia)
            {
                DrawRow(new Rect(0f, top, rect.width, RowHeight), "Logia body", "Always on", true, LogiaBody.Describe(fruit));
                top += RowHeight;
            }

            foreach (var entry in info.abilities)
            {
                var unlocked = fruit.Level >= entry.level;
                DrawRow(new Rect(0f, top, rect.width, RowHeight), entry.ability.LabelCap, unlocked ? "Unlocked" : $"Level {entry.level}",
                    unlocked, entry.ability.description);
                top += RowHeight;
            }

            foreach (var passive in info.passives)
            {
                var unlocked = fruit.Level >= passive.level;
                DrawRow(new Rect(0f, top, rect.width, RowHeight), passive.label, unlocked ? "Always on" : $"Level {passive.level}",
                    unlocked, passive.description);
                top += RowHeight;
            }
        }

        private static void DrawRow(Rect row, string label, string state, bool unlocked, string tooltip)
        {
            if (Mouse.IsOver(row)) Widgets.DrawHighlight(row);
            GUI.color = unlocked ? Color.white : Color.gray;
            Widgets.Label(row, label);
            Text.Anchor = TextAnchor.UpperRight;
            Widgets.Label(row, state);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;

            TooltipHandler.TipRegion(row, tooltip);
        }
    }
}

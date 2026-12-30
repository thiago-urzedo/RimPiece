using System;
using RimPiece.Core.Powers;
using RimPiece.Core.UI;
using RimPiece.Haki.Components;
using UnityEngine;
using Verse;

namespace RimPiece.Haki.UI
{
    /// <summary>The Haki page of the RimPiece tab: each Haki with its level and what it unlocks.</summary>
    [StaticConstructorOnStartup]
    public static class HakiPage
    {
        private const float RowHeight = 128f;
        private const float HighestRow = 146f;
        private const float IconSize = 84f;
        private const float SkillIconSize = 36f;

        private static readonly Color ArmamentColor = new Color(0.36f, 0.40f, 0.45f);
        private static readonly Color ObservationColor = new Color(0.14f, 0.41f, 0.71f);
        private static readonly Color ConquerorColor = new Color(0.70f, 0.15f, 0.12f);

        private static readonly Texture2D ArmamentIcon = Tex("Armament");
        private static readonly Texture2D ObservationIcon = Tex("Observation");
        private static readonly Texture2D ConquerorIcon = Tex("Conqueror");

        private static readonly Skill[] ArmamentSkills =
        {
            new Skill("Hardening", "Hardening", 0, haki => haki.DescribeHardening()),
            new Skill("Emission", "Emission", CompHaki.EmissionLevel, haki => haki.DescribeEmission()),
            new Skill("Ryuo", "Ryuo", CompHaki.RyuoLevel, haki => haki.DescribeRyuo()),
            new Skill("Internal destruction", "InternalDestruction", CompHaki.InternalDestructionLevel, haki => haki.DescribeInternalDestruction()),
        };

        private static readonly Skill[] ObservationSkills =
        {
            new Skill("Keen senses", "KeenSenses", 0, haki => haki.DescribeKeenSenses()),
            new Skill("Evade projectiles", "EvadeProjectiles", CompHaki.EvasionLevel, haki => haki.DescribeEvasion()),
            new Skill("Sense hidden", "SenseHidden", CompHaki.PresenceSenseLevel, haki => haki.DescribePresenceSense()),
            new Skill("Future Sight, Focus", "FutureSight", CompHaki.FutureSightLevel, haki => haki.DescribeFutureSight()),
        };

        private static readonly Skill[] ConquerorSkills =
        {
            new Skill("King's Pressure", "KingsPressure", CompHaki.PressureLevel, haki => haki.DescribePressure()),
            new Skill("Controlled pressure", "ControlledPressure", CompHaki.ControlLevel, haki => haki.DescribeControl()),
            new Skill("Infusion", "Infusion", CompHaki.InfusionLevel, haki => haki.DescribeInfusion()),
        };

        private readonly struct Skill
        {
            public readonly string Label;
            public readonly Texture2D Icon;
            public readonly int Level;
            public readonly Func<CompHaki, string> Describe;

            public Skill(string label, string icon, int level, Func<CompHaki, string> describe)
            {
                Describe = describe;
                Label = label;
                Icon = Tex(icon);
                Level = level;
            }
        }

        private static Texture2D Tex(string name)
        {
            return ContentFinder<Texture2D>.Get("UI/RimPiece/" + name);
        }

        private static int RowsFor(CompHaki haki)
        {
            return haki.IsConqueror ? 3 : 2;
        }

        public static float HeightFor(CompHaki haki)
        {
            return RowHeight * RowsFor(haki);
        }

        public static void Draw(Rect rect, CompHaki haki)
        {
            var row = new Rect(rect.x, rect.y, rect.width, Mathf.Min(rect.height / RowsFor(haki), HighestRow));

            var level = haki.ArmamentLevel;
            var heading = DrawRow(row, ArmamentIcon, ArmamentSkills, haki, level, "Armament level", haki.ArmamentOverview());
            Poster.Progress(heading, "Armament", PosterFont.Large, $"Level {level}", haki.Armament, ArmamentColor);
            row.y += row.height;

            level = haki.ObservationLevel;
            heading = DrawRow(row, ObservationIcon, ObservationSkills, haki, level, "Observation level", haki.ObservationOverview());
            Poster.Progress(heading, "Observation", PosterFont.Large, $"Level {level}", haki.Observation, ObservationColor);
            row.y += row.height;

            if (!haki.IsConqueror) return;

            level = haki.ConquerorLevel;
            heading = DrawRow(row, ConquerorIcon, ConquerorSkills, haki, level, "combined level", haki.ConquerorOverview());
            // Both of the other Haki at their highest
            const int highest = LevelTrack.MaxLevel * 2;
            Poster.Progress(heading, "Conqueror", PosterFont.Large, level >= CompHaki.PressureLevel ? "Awakened" : "Dormant",
                $"Combined level {level} / {highest}", (float)level / highest, ConquerorColor);
        }

        /// <summary>Draws one Haki, except its heading. Returns the place for that.</summary>
        private static Rect DrawRow(Rect row, Texture icon, Skill[] skills, CompHaki haki, int level, string levelName, string tooltip)
        {
            Poster.Line(row.x, row.y, row.width);
            row.yMin += 1f;

            // Heading and two lines of skills, in the middle of the row
            var skillHeight = Mathf.Min(SkillIconSize, (row.height - 40f) / 2f);
            var gap = row.height > 115f ? 4f : 1f;
            var iconSize = Mathf.Min(IconSize, row.height - 16f);
            var x = row.x + iconSize + 17f;
            var width = row.xMax - x - 3f;
            var heading = new Rect(x, Mathf.Round(row.center.y - (38f + skillHeight * 2f + gap) / 2f), width, 34f);

            // The icon and the heading tell about the Haki itself, and each skill about its own
            var iconArea = new Rect(row.x, row.y, x - row.x - 7f, row.height);
            Poster.Hover(iconArea, tooltip);
            Poster.Hover(new Rect(x - 4f, row.y, width + 7f, heading.yMax - row.y), tooltip);
            Poster.Icon(new Rect(row.x + 3f, Mathf.Round(row.center.y - iconSize / 2f), iconSize, iconSize), icon);

            // The right column is wider, for the longer names
            const float columnGap = 10f;
            var leftWidth = Mathf.Round(width * 0.46f);
            for (var i = 0; i < skills.Length; i++)
            {
                var place = new Rect(x, heading.yMax + 4f + i / 2 * (skillHeight + gap), leftWidth, skillHeight);
                if (i % 2 == 1)
                {
                    place.x += leftWidth + columnGap;
                    place.width = width - leftWidth - columnGap;
                }

                DrawSkill(place, skills[i], haki, level < skills[i].Level, levelName);
            }

            return heading;
        }

        private static void DrawSkill(Rect rect, Skill skill, CompHaki haki, bool locked, string levelName)
        {
            var tooltip = skill.Label.Bold() + "\n\n" + skill.Describe(haki);
            if (locked) tooltip += $"\n\nUnlocks at {levelName} {skill.Level}.";
            Poster.Hover(rect, tooltip);
            Poster.Icon(new Rect(rect.x, rect.y, rect.height, rect.height), skill.Icon, locked);

            var text = rect;
            text.xMin += rect.height + 8f;
            text.xMax -= 2f;
            if (locked)
            {
                var levelText = $"Lv {skill.Level}";
                Poster.Label(text, levelText, PosterFont.Small, TextAnchor.MiddleRight, faded: true);
                text.width -= PosterFont.Small.WidthOf(levelText) + 5f;
            }

            Poster.Label(text, skill.Label, PosterFont.Small, faded: locked);
        }
    }
}

using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimPiece.Haki.Components
{
    public enum SignatureMove
    {
        None,
        RaimeiHakke,
        GalaxyImpact,
        Kamusari
    }

    public sealed class SignatureMoveInfo
    {
        public static readonly SignatureMoveInfo[] All =
        {
            new SignatureMoveInfo(SignatureMove.RaimeiHakke, "Raimei Hakke", 30, "blunt weapon",
                "Cross the distance in a flash of black lightning and swing with everything. One enemy takes a crushing blow, flies back and may be knocked out.",
                HasBluntWeapon, () => HakiDefOf.RimPieceRaimeiHakke),
            new SignatureMoveInfo(SignatureMove.GalaxyImpact, "Galaxy Impact", 34, "bare hands",
                "Leap and slam a fist into the ground. The shockwave devastates everyone and everything around it, friends included.",
                pawn => pawn.equipment?.Primary == null, () => HakiDefOf.RimPieceGalaxyImpact),
            new SignatureMoveInfo(SignatureMove.Kamusari, "Kamusari", 36, "blade",
                "One devastating swing cuts down everyone in front of the user, friends included, and the burst of will knocks out the weak around them.",
                HasBlade, () => HakiDefOf.RimPieceKamusari),
        };

        public readonly SignatureMove Move;
        public readonly string Label;
        public readonly int Level;
        public readonly string Weapon;
        public readonly string Description;
        private readonly Func<Pawn, bool> _fits;
        private readonly Func<AbilityDef> _ability;

        private SignatureMoveInfo(SignatureMove move, string label, int level, string weapon, string description,
            Func<Pawn, bool> fits, Func<AbilityDef> ability)
        {
            Move = move;
            Label = label;
            Level = level;
            Weapon = weapon;
            Description = description;
            _fits = fits;
            _ability = ability;
        }

        public static SignatureMoveInfo Of(SignatureMove move)
        {
            return All.First(info => info.Move == move);
        }

        public AbilityDef Ability => _ability();

        public bool FitsWeaponOf(Pawn pawn)
        {
            return _fits(pawn);
        }

        public static Tool StrongestTool(Thing weapon)
        {
            return StrongestTool(weapon.def);
        }

        public static Tool StrongestTool(ThingDef weapon)
        {
            return weapon.tools.NullOrEmpty() ? null : weapon.tools.MaxBy(tool => tool.power);
        }

        public static Tool StrongestCut(Thing weapon)
        {
            var cuts = weapon.def.tools?.Where(tool => tool.VerbsProperties.Any(verb => verb.meleeDamageDef == DamageDefOf.Cut)).ToList();
            return cuts.NullOrEmpty() ? null : cuts.MaxBy(tool => tool.power);
        }

        private static bool HasBluntWeapon(Pawn pawn)
        {
            var weapon = pawn.equipment?.Primary;
            return weapon != null && weapon.def.IsMeleeWeapon && IsBlunt(StrongestTool(weapon));
        }

        private static bool HasBlade(Pawn pawn)
        {
            var weapon = pawn.equipment?.Primary;
            return weapon != null && weapon.def.IsMeleeWeapon && !IsBlunt(StrongestTool(weapon)) && StrongestCut(weapon) != null;
        }

        public static bool IsBlunt(Tool tool)
        {
            return tool != null && tool.VerbsProperties.Any(verb => verb.meleeDamageDef?.armorCategory == DamageDefOf.Blunt.armorCategory);
        }
    }
}

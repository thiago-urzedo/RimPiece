using RimWorld;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Stats
{
    public class StatPartHakiArmor : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (!req.HasThing) return;

            var p = req.Thing as Pawn;
            if (p == null) return;

            var haki = p.GetComp<CompHaki>();
            if (haki == null) return;
            
            if (haki.IsHardened)
            {
                var bonus = haki.GetArmorBonus();
                val += bonus; 
            }
            
            if (haki.IsInfused)
            {
                var bonus = haki.GetInfusionArmor();
                val += bonus; 
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (!req.HasThing) return null;

            var p = req.Thing as Pawn;
            if (p == null) return null;

            var haki = p.GetComp<CompHaki>();
            if (haki == null) return null;
            
            var text = "";
            
            if (haki.IsHardened)
            {
                var bonus = haki.GetArmorBonus();
                text += $"Armament Haki (Lv {haki.ArmamentLevel}): +{bonus.ToStringPercent()}\n";
            }
            
            if (haki.IsInfused)
            {
                var bonus = haki.GetInfusionArmor();
                text += $"Conqueror's Haki: +{bonus.ToStringPercent()}\n";
            }
            
            return text;
        }
    }
}
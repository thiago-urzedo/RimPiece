using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimPiece.Core.Abilities
{
    /// <summary>The button of an AbilityToggle: an ability button with a checkmark that shows whether it is on.</summary>
    [StaticConstructorOnStartup]
    public class CommandToggleAbility : Command_Ability
    {
        private const float CheckboxSize = 24f;

        public CommandToggleAbility(Ability ability, Pawn pawn) : base(ability, pawn)
        {
        }

        private AbilityToggle Toggle => (AbilityToggle)ability;

        public override SoundDef CurActivateSound =>
            Toggle.Active ? SoundDefOf.Checkbox_TurnedOff : SoundDefOf.Checkbox_TurnedOn;

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            var result = base.GizmoOnGUI(topLeft, maxWidth, parms);
            var checkbox = new Rect(topLeft.x + GetWidth(maxWidth) - CheckboxSize, topLeft.y, CheckboxSize, CheckboxSize);
            GUI.DrawTexture(checkbox, Toggle.Active ? Widgets.CheckboxOnTex : Widgets.CheckboxOffTex);
            return result;
        }

        // Doesn't call the base method, because that one starts casting
        public override void ProcessInput(Event ev)
        {
            CurActivateSound?.PlayOneShotOnCamera();
            Toggle.Toggle();
        }

        // With several pawns selected, one click only changes the ones in the same state
        public override bool InheritInteractionsFrom(Gizmo other)
        {
            return other is CommandToggleAbility command && command.Toggle.Active == Toggle.Active;
        }
    }
}

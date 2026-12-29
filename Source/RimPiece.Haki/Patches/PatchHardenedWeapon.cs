using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using Verse;
using RimPiece.Haki.Components;

namespace RimPiece.Haki.Patches
{
    /// <summary>Draws the weapon in a hardened pawn's hands in black.</summary>
    [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
    public static class PatchHardenedWeapon
    {
        private static readonly Color HardenedColor = new Color(0.16f, 0.14f, 0.2f);
        private static readonly Dictionary<Material, Material> Blackened = new Dictionary<Material, Material>();

        private static readonly MethodInfo DrawMesh = AccessTools.Method(typeof(Graphics), nameof(Graphics.DrawMesh),
            new[] { typeof(Mesh), typeof(Matrix4x4), typeof(Material), typeof(int) });

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var found = false;
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(DrawMesh))
                {
                    // On the stack: mesh, matrix, material, layer. Swap the material and put the layer back.
                    found = true;
                    yield return new CodeInstruction(OpCodes.Pop);
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return CodeInstruction.Call(typeof(PatchHardenedWeapon), nameof(MaterialFor));
                    yield return new CodeInstruction(OpCodes.Ldc_I4_0);
                }

                yield return instruction;
            }

            if (!found) Log.Warning("[Rim Piece] Could not find where weapons are drawn, so hardened weapons won't turn black.");
        }

        public static Material MaterialFor(Material material, Thing weapon)
        {
            if (material == null || !(weapon.ParentHolder is Pawn_EquipmentTracker tracker)) return material;

            var haki = tracker.pawn?.GetComp<CompHaki>();
            if (haki == null || !haki.IsHardened) return material;

            if (!Blackened.TryGetValue(material, out var black) || black == null)
            {
                black = new Material(material) { shader = ShaderDatabase.Cutout, color = HardenedColor };
                Blackened[material] = black;
            }

            return black;
        }
    }
}

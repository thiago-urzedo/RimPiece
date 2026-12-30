using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Zoan
{
    public class PawnRenderNodeFlames : PawnRenderNode
    {
        public PawnRenderNodeFlames(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree) : base(pawn, props, tree)
        {
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            foreach (var graphic in base.GraphicsFor(pawn)) yield return graphic;

            const string side = "_south";
            foreach (var name in ContentFinder<Texture2D>.GetAllInFolder(Props.texPath).Select(texture => texture.name)
                         .Where(name => name.EndsWith(side)).OrderBy(name => name))
            {
                yield return GraphicDatabase.Get<Graphic_Multi>($"{Props.texPath}/{name.Substring(0, name.Length - side.Length)}",
                    Props.shaderTypeDef.Shader, Vector2.one, ColorFor(pawn));
            }
        }
    }

    public class PawnRenderNodeWorkerFlames : PawnRenderNodeWorker_Body
    {
        private const int TicksPerFrame = 4;

        protected override Graphic GetGraphic(PawnRenderNode node, PawnDrawParms parms)
        {
            var frames = node.Graphics.Count - 1;
            if (frames < 1 || parms.Portrait) return base.GetGraphic(node, parms);

            return node.Graphics[1 + (Find.TickManager.TicksGame + parms.pawn.thingIDNumber * 7) / TicksPerFrame % frames];
        }
    }
}

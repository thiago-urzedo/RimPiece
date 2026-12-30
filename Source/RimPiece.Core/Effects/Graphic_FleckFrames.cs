using System.Linq;
using UnityEngine;
using Verse;

namespace RimPiece.Core.Effects
{
    public class FrameGraphicData : GraphicData
    {
        public float framesPerSecond = 12f;
        public bool loop;
    }

    public class Graphic_FleckFrames : Graphic_Fleck
    {
        private Graphic_Fleck[] _frames;

        private FrameGraphicData FrameData => (FrameGraphicData)data;

        public override void Init(GraphicRequest req)
        {
            data = req.graphicData;
            path = req.path;
            color = req.color;
            drawSize = req.drawSize;
            _frames = ContentFinder<Texture2D>.GetAllInFolder(req.path).OrderBy(texture => texture.name)
                .Select(texture => (Graphic_Fleck)GraphicDatabase.Get(typeof(Graphic_Fleck), $"{req.path}/{texture.name}",
                    req.shader, req.drawSize, req.color, req.colorTwo, data, req.shaderParameters))
                .ToArray();
            if (_frames.Length == 0)
            {
                Log.Error($"No textures found at {req.path}");
                return;
            }

            mat = _frames[0].MatSingle;
        }

        public Material MaterialAt(float seconds, int offset = 0) => _frames[FrameAt(seconds, offset)].MatSingle;

        public override void DrawFleck(FleckDrawData drawData, DrawBatch batch)
        {
            _frames[FrameAt(drawData.ageSecs, (int)drawData.id & 0xFF)].DrawFleck(drawData, batch);
        }

        private int FrameAt(float seconds, int offset)
        {
            var frame = (int)(seconds * FrameData.framesPerSecond);
            return FrameData.loop ? (frame + offset) % _frames.Length : Mathf.Min(frame, _frames.Length - 1);
        }
    }
}

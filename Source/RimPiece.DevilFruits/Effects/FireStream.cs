using RimPiece.Core.Effects;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public class FireStream
    {
        private const int Slices = 40;
        private const int Rows = 8;
        private const float LengthPerWidth = 2f;
        private const float FlowPerSecond = 3.5f;
        private const float TailWidth = 0.45f;
        private const float FrontWidth = 0.35f;

        private readonly Vector3[] _corners = new Vector3[(Slices + 1) * (Rows + 1)];
        private readonly Vector2[] _uvs = new Vector2[(Slices + 1) * (Rows + 1)];
        private Mesh _mesh;

        public static float TailWidthOf(float width) => width * TailWidth;

        public void Draw(Vector3 start, Vector3 end, float altitude, float width, float tailLength, float seconds)
        {
            var length = (end - start).MagnitudeHorizontal();
            if (length < 0.1f) return;

            if (_mesh == null) _mesh = MakeMesh();
            for (var i = 0; i <= Slices; i++)
            {
                var along = i / (float)Slices * length;
                var tail = Mathf.Sin(Mathf.Clamp01(along / tailLength) * Mathf.PI / 2f) * Mathf.Lerp(TailWidth, 1f, Mathf.Clamp01(along / 3f));
                var front = Mathf.Lerp(FrontWidth, 1f, Mathf.SmoothStep(0f, 1f, (length - along) / width));
                var sway = 1f + 0.1f * Mathf.Sin(along * 1.7f - seconds * 22f);
                var u = along / (width * LengthPerWidth) - seconds * FlowPerSecond;
                for (var j = 0; j <= Rows; j++)
                {
                    var across = j / (float)Rows;
                    var corner = i * (Rows + 1) + j;
                    _corners[corner] = new Vector3((across - 0.5f) * width * tail * front * sway, 0f, along);
                    _uvs[corner] = new Vector2(u, across);
                }
            }

            _mesh.vertices = _corners;
            _mesh.uv = _uvs;
            _mesh.RecalculateBounds();

            start.y = altitude;
            var material = ((Graphic_FleckFrames)FruitDefOf.RimPieceFireStream.graphicData.Graphic).MaterialAt(seconds);
            Graphics.DrawMesh(_mesh, start, Quaternion.AngleAxis((end - start).AngleFlat(), Vector3.up), material, 0);
        }

        public void Clear()
        {
            if (_mesh != null) Object.Destroy(_mesh);
            _mesh = null;
        }

        private Mesh MakeMesh()
        {
            var triangles = new int[Slices * Rows * 6];
            var next = 0;
            for (var i = 0; i < Slices; i++)
            {
                for (var j = 0; j < Rows; j++)
                {
                    var corner = i * (Rows + 1) + j;
                    var ahead = corner + Rows + 1;
                    triangles[next++] = corner;
                    triangles[next++] = ahead;
                    triangles[next++] = corner + 1;
                    triangles[next++] = corner + 1;
                    triangles[next++] = ahead;
                    triangles[next++] = ahead + 1;
                }
            }

            var mesh = new Mesh { name = "RimPieceFireStream", vertices = _corners, uv = _uvs, triangles = triangles };
            mesh.MarkDynamic();
            return mesh;
        }
    }
}

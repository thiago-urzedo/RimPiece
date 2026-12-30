using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimPiece.DevilFruits.Effects
{
    public static class FirePath
    {
        public static float Along(IntVec3 origin, IntVec3 cell, Vector3 direction, out float aside)
        {
            var offset = (cell - origin).ToVector3();
            var along = Vector3.Dot(offset, direction);
            aside = (offset - direction * along).magnitude;
            return along;
        }

        public static List<IntVec3> Cells(IntVec3 origin, Vector3 direction, float length, Func<float, float> halfWidthAt, Map map)
        {
            var cells = new List<IntVec3>();
            foreach (var cell in GenRadial.RadialCellsAround(origin, length, false))
            {
                if (!cell.InBounds(map)) continue;

                var along = Along(origin, cell, direction, out var aside);
                if (along <= 0f || aside > halfWidthAt(along)) continue;
                if (GenSight.LineOfSight(origin, cell, map, skipFirstCell: true)) cells.Add(cell);
            }

            return cells;
        }

        public static IntVec3 LastOpenCell(IntVec3 origin, Vector3 direction, List<IntVec3> cells, Map map)
        {
            var last = origin;
            var farthest = 0f;
            foreach (var cell in cells)
            {
                var along = Along(origin, cell, direction, out var aside);
                if (aside > 0.5f || along <= farthest || !cell.CanBeSeenOver(map)) continue;

                farthest = along;
                last = cell;
            }

            return last;
        }
    }
}

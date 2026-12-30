using UnityEngine;
using Verse;

namespace RimPiece.Core.Effects
{
    public static class FleckThrower
    {
        public static void Throw(FleckDef def, Vector3 position, Map map, float size, float angle = 0f, float speed = 0f,
            float rotation = 0f, float spin = 0f, Color? color = null)
        {
            if (map == null || !position.ShouldSpawnMotesAt(map)) return;

            map.flecks.CreateFleck(new FleckCreationData
            {
                def = def,
                spawnPosition = position,
                scale = size,
                velocityAngle = angle,
                velocitySpeed = speed,
                rotation = rotation,
                rotationRate = spin,
                instanceColor = color,
                ageTicksOverride = -1
            });
        }
    }
}

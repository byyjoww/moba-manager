using Manager.Battles;
using UnityEngine;

namespace Manager.Maps
{
    public static class MapInfoExtensions
    {
        public static Vector2 GetNexusPosition(this Map map, TeamSide team)
        {
            return team == TeamSide.Blue 
                ? map.BlueStructures.Nexus.Position 
                : map.RedStructures.Nexus.Position;
        }
    }
}

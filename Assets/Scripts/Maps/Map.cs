using Manager.Battles;
using Pathfinding;
using System.Collections.Generic;

namespace Manager.Maps
{
    public struct Map
    {
        public TeamStructures BlueStructures;
        public TeamStructures RedStructures;
        public TeamJungle BlueJungle;
        public TeamJungle RedJungle;
        public MonsterCamp Baron;
        public MonsterCamp Dragon;

        // cached minion paths
        public Dictionary<TeamSide, Dictionary<Lane, ABPath>> Paths;
    }
}

using UnityEngine;

namespace Manager.Maps
{
    public struct Nexus : IMapStructure
    {
        public string Name { get; set;  }
        public Vector2 Position { get; set; }
        public int Health { get; set; }
    }
}

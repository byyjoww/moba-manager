using UnityEngine;

namespace Manager.Maps
{
    public struct Nexus : IMapStructure
    {
        public string Name { get; set;  }
        public Vector2 Position { get; set; }
        public int Health { get; set; }
        public int Armor {  get; set; }
        public int MagicResist { get; set; }
        public int Damage { get; set; }
        public float AttackInterval { get; set; }
        public float AttackRange { get; set; }
        public float HitDelay { get; set; }
    }
}

using UnityEngine;

namespace Manager.Maps
{
    public struct MonsterCamp : IMapUnit
    {
        public string Name { get; set; }
        public Vector2 Position { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }
        public float AttackInterval { get; set; }
        public float HitDelay { get; set; }
    }
}

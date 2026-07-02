using UnityEngine;

namespace Manager.Maps
{
    public struct MonsterCamp : IMapUnit
    {
        public string Name { get; set; }
        public Vector2 Position { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }
        public int Armor { get; set; }
        public int MagicResist { get; set; }
        public float AttackInterval { get; set; }
        public float AttackRange { get; set; }
        public float HitDelay { get; set; }

        // jungle camp
        public float RespawnTime { get; set; }
        public float SpawnDelay { get; set; }
    }
}

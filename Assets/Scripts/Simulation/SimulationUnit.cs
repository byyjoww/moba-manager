using SLS.Combat;
using SLS.Combat.Resources;
using UnityEngine;

namespace Manager.Simulations
{
    public class SimulationUnit
    {
        public string Id;

        // movement
        public Vector2 Position;
        public float MoveTimer;
        public float MoveSpeed;

        // health
        public Health<ISource> Health;
        public string Target;

        // attack
        public float Damage;
        public float AttackSpeed;
        public float AttackTimer;
        public float HitDelay;       
    }
}
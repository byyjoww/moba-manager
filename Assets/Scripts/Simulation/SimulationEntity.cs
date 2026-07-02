using Manager.Battles;
using SLS.Combat;
using SLS.Combat.Resources;
using UnityEngine;

namespace Manager.Simulations
{
    public class SimulationEntity : ISimulationTarget, ISimulationSource
    {
        public string Id { get; set; }
        public Vector2 Position { get; set; }
        public TeamSide Side { get; set; }

        public Health<ISource> Health { get; set; }
        public ISimulationTarget Target { get; set; }

        public int Damage { get; set; }
        public int Armor { get; set; }
        public int MagicResist { get; set; }
        public float AttackInterval { get; set; }
        public float AttackRange { get; set; }
        public float AttackTimer { get; set; }
        public float HitDelay { get; set; }

        public void SetTarget(ISimulationTarget target)
        {
            Target = target;
        }

        public void TickAttackTimer(float t)
        {
            AttackTimer -= t;
        }

        public void ResetAttackTimer()
        {
            AttackTimer = AttackInterval;
        }

        public virtual bool CanAttack(ISimulationTarget target)
        {
            return !target.Health.IsDead && target.Side != Side;
        }

        public virtual bool CanHeal(ISimulationTarget target)
        {
            return !target.Health.IsDead && target.Side == Side;
        }
    }
}
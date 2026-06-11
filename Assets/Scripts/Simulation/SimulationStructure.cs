using SLS.Combat;
using SLS.Combat.Resources;

namespace Manager.Simulations
{
    public class SimulationStructure
    {
        // health
        public Health<ISource> Health;

        // attack
        public float AttackTimer;
        public float HitDelay;
    }
}
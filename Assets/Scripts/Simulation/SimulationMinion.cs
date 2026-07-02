using Manager.Battles;
using Manager.Maps;

namespace Manager.Simulations
{
    public class SimulationMinion : SimulationUnit
    {
        public enum MinionType
        {
            Melee,
            Caster,
            Siege,
            Super,
        }
        
        public MinionType Type { get; set; }
        public Lane Lane { get; set; }
        public float PathProgress { get; set; }

        public override string ToString()
        {
            return $"{Id}_{Type.ToString().ToLower()}_{Side.ToString().ToLower()}_{Lane.ToString().ToLower()}";
        }
    }
}
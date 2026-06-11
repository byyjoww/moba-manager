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
        
        public MinionType Type;
        public TeamSide Side;
        public Lane Lane;
        public float PathProgress;

        public override string ToString()
        {
            return $"{Id}_{Type.ToString().ToLower()}_{Side.ToString().ToLower()}_{Lane.ToString().ToLower()}";
        }
    }
}
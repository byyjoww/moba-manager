using Manager.Maps;
using System.Collections.Generic;

namespace Manager.Simulations
{
    public class SimulationMap
    {
        public Lane[] Lanes = new Lane[] { Lane.Top, Lane.Mid, Lane.Bot };
        public List<SimulationMinion> Minions = new List<SimulationMinion>();
        public List<SimulationMonster> Monsters = new List<SimulationMonster>();
        public List<SimulationStructure> Structures = new List<SimulationStructure>();
    }
}
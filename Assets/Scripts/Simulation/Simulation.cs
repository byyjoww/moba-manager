using Manager.Battles;
using System.Collections.Generic;

namespace Manager.Simulations
{
    public struct Simulation
    {
        public Battle Battle;
        public string Winner;
        public int Seed;
        public List<ISimulationFrame> Events;
    }
}
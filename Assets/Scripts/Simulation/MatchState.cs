using Manager.Battles;
using System.Collections.Generic;

namespace Manager.Simulations
{
    public class MatchState
    {
        public float Time;
        public int Tick;
        public float MinionWave;
        public int TotalMinionsSummoned;

        // minion data
        public Queue<(float, SimulationEntity)> Spawns;
        public Queue<(float, SimulationAttack)> Attacks;

        public SimulationMap Map;

        public TeamSide[] Teams = new TeamSide[] { TeamSide.Blue, TeamSide.Red };

        public SimulationTeam Blue;
        public SimulationTeam Red;
    }
}
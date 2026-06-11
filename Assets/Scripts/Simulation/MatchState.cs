using Manager.Battles;

namespace Manager.Simulations
{
    public class MatchState
    {
        public float Time;
        public float Wave;

        public SimulationMap Map;

        public TeamSide[] Teams = new TeamSide[] { TeamSide.Blue, TeamSide.Red };
        public SimulationTeam Blue;
        public SimulationTeam Red;
    }
}
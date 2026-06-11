namespace Manager.Simulations
{
    public class SimulationMonster : SimulationUnit
    {
        public enum MonsterType
        {
            Krugs,
            Chickens,
            Wolf,
        }

        public MonsterType Type;
    }
}
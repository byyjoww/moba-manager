namespace Manager.Battles
{
    public interface IBattleSimulator
    {
        Simulation Simulate(Battle battle);
    }
}

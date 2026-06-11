using Manager.Battles;

namespace Manager.Simulations
{
    public interface IBattleSimulator
    {
        Simulation Simulate(Battle battle);
    }
}

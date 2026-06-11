namespace Manager.Simulations
{
    public interface ISimulationFrame
    {
        float Time { get; }
        string Description { get; }
    }
}
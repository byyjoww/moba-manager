using Manager.Battles;
using SLS.Combat;
using UnityEngine;

namespace Manager.Simulations
{
    public interface ISimulationSource
    {
        string Id { get; }
        Vector2 Position { get; }
        int Damage { get; set; }
    }
}
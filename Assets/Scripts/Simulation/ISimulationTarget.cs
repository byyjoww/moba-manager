using Manager.Battles;
using SLS.Combat;
using SLS.Combat.Resources;
using UnityEngine;

namespace Manager.Simulations
{
    public interface ISimulationTarget
    {
        public string Id { get; }
        public Health<ISource> Health { get; }
        public Vector2 Position { get; }
        TeamSide Side { get; }

        public int Armor { get; }
        public int MagicResist { get; }
    }
}
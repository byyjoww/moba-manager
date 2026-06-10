using System.Collections.Generic;

namespace Manager.Battles
{
    public struct PlayerData : IPlayerData
    {
        public string Name;
        public List<string> ComfortPicks;
        public Dictionary<string, float> Stats;

        string IPlayerData.Name => Name;
    }
}

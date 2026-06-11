using Manager.Battles;
using System.Collections.Generic;

namespace Manager.Players
{
    public struct PlayerData : IPlayerData
    {
        public string Name;
        public List<string> ComfortPicks;
        public Dictionary<string, float> Stats;
        public PlayerPerformance Performance;

        string IPlayerData.Name => Name;
        PlayerPerformance IPlayerData.Performance => Performance;

        public float GetChampionMastery(string championName)
        {
            return Performance.GetChampionMastery(championName);
        }

        public float GetRoleMastery(Role role)
        {
            return Performance.GetRoleMastery(role);
        }
    }
}

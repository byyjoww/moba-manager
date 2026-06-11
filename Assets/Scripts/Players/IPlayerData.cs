using Manager.Battles;

namespace Manager.Players
{
    public interface IPlayerData
    {
        string Name { get; }
        PlayerPerformance Performance { get; }

        float GetChampionMastery(string championName);
        float GetRoleMastery(Role role);
    }
}

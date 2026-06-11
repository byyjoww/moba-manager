using Manager.Spells;

namespace Manager.Champions
{
    public interface IChampion
    {
        string Name { get; }
        ChampionStats Stats { get; }
        ChampionSpell[] Spells { get; }
    }
}

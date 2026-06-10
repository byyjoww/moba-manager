namespace Manager.Battles
{
    public interface IChampion
    {
        string Name { get; }
        ChampionStats Stats { get; }
        ChampionSpell[] Spells { get; }
    }
}

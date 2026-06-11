using Manager.Spells;

namespace Manager.Champions
{
    public class Champion : IChampion
    {
        public string Name;
        public ChampionStats Stats;
        public ChampionSpell[] Spells;

        string IChampion.Name => Name;
        ChampionStats IChampion.Stats => Stats;
        ChampionSpell[] IChampion.Spells => Spells;
    }
}

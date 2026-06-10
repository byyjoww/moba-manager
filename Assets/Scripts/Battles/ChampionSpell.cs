namespace Manager.Battles
{
    public class ChampionSpell : ISpell
    {
        public string Name;
        public ChampionSpellLevel[] Levels;

        string ISpell.Name => Name;
        float ISpell.Cooldown => Levels != null && Levels.Length > 0 ? Levels[0].Cooldown : 0f;
    }
}

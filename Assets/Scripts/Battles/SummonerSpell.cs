namespace Manager.Battles
{
    public class SummonerSpell : ISpell
    {
        public string Name;
        public float Cooldown;

        string ISpell.Name => Name;
        float ISpell.Cooldown => Cooldown;
    }
}

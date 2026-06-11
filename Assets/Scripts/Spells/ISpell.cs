namespace Manager.Spells
{
    public interface ISpell
    {
        string Name { get; }
        float Cooldown { get; }
    }
}

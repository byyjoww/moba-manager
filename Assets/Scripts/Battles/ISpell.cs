namespace Manager.Battles
{
    public interface ISpell
    {
        string Name { get; }
        float Cooldown { get; }
    }
}

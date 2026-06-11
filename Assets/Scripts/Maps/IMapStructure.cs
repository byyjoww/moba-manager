namespace Manager.Maps
{
    public interface IMapStructure : IMapElement
    {
        public string Name { get; }
        public int Health { get; }
    }
}

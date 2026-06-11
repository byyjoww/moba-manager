namespace Manager.Maps
{
    public interface IMapUnit : IMapElement
    {
        public string Name { get; }
        public int Health { get; }
        public int Damage { get; }
        public float AttackInterval { get; }
        public float HitDelay { get; }
    }
}

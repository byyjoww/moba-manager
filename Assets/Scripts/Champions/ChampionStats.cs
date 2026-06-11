namespace Manager.Champions
{
    public struct ChampionStats
    {
        // base stats
        public float Health;
        public float HealthRegen;
        public float Mana;
        public float ManaRegen;
        public float AttackDamage;
        public float AbilityPower;
        public float AttackSpeed;
        public float Armor;
        public float MagicResist;

        // growth stats
        public float HealthGrowth;
        public float HealthRegenGrowth;
        public float ManaGrowth;
        public float ManaRegenGrowth;
        public float AttackDamageGrowth;
        public float AbilityPowerGrowth;
        public float AttackSpeedGrowth;
        public float ArmorGrowth;
        public float MagicResistGrowth;

        // util stats
        public float MoveSpeed;
        public float Range;
    }
}

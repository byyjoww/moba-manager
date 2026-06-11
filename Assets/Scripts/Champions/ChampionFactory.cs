using Manager.Spells;

namespace Manager.Champions
{
    public class ChampionFactory
    {
        private readonly SpellFactory spellFactory;

        public ChampionFactory(SpellFactory spellFactory)
        {
            this.spellFactory = spellFactory;
        }

        public Champion[] CreateChampions()
        {
            return new Champion[]
            {
                new Champion
                {
                    Name = "Olaf",
                    Stats = new ChampionStats
                    {
                        Health = 645f,
                        HealthRegen = 6.5f,
                        Mana = 316f,
                        ManaRegen = 7.5f,
                        AttackDamage = 68f,
                        AttackSpeed = 0.72f,
                        Armor = 35f,
                        MagicResist = 32f,

                        HealthGrowth = 119f,
                        HealthRegenGrowth = 0.6f,
                        ManaGrowth = 50f,
                        ManaRegenGrowth = 0.6f,
                        AttackDamageGrowth = 4.7f,
                        AttackSpeedGrowth = 2.7f,
                        ArmorGrowth = 4.2f,
                        MagicResistGrowth = 2.05f,

                        MoveSpeed = 350f,
                        Range = 125f,
                    },
                    Spells = spellFactory.CreateChampionSpells("Olaf"),
                },
                new Champion
                {
                    Name = "Jax",
                    Stats = new ChampionStats
                    {
                        Health = 650f,
                        HealthRegen = 8.5f,
                        Mana = 339f,
                        ManaRegen = 8.2f,
                        AttackDamage = 68f,
                        AttackSpeed = 0.638f,
                        Armor = 36f,
                        MagicResist = 32f,

                        HealthGrowth = 103f,
                        HealthRegenGrowth = 0.55f,
                        ManaGrowth = 52f,
                        ManaRegenGrowth = 0.7f,
                        AttackDamageGrowth = 4.25f,
                        AttackSpeedGrowth = 3.4f,
                        ArmorGrowth = 4.2f,
                        MagicResistGrowth = 2.05f,

                        MoveSpeed = 350f,
                        Range = 125f,
                    },
                    Spells = spellFactory.CreateChampionSpells("Jax"),
                },
                new Champion
                {
                    Name = "Annie",
                    Stats = new ChampionStats
                    {
                        Health = 560f,
                        HealthRegen = 5.5f,
                        Mana = 418f,
                        ManaRegen = 8f,
                        AttackDamage = 50f,
                        AttackSpeed = 0.61f,
                        Armor = 23f,
                        MagicResist = 30f,

                        HealthGrowth = 96f,
                        HealthRegenGrowth = 0.55f,
                        ManaGrowth = 25f,
                        ManaRegenGrowth = 0.8f,
                        AttackDamageGrowth = 2.65f,
                        AttackSpeedGrowth = 1.36f,
                        ArmorGrowth = 4f,
                        MagicResistGrowth = 1.3f,

                        MoveSpeed = 335f,
                        Range = 625f,
                    },
                    Spells = spellFactory.CreateChampionSpells("Annie"),
                },
                new Champion
                {
                    Name = "Vayne",
                    Stats = new ChampionStats
                    {
                        Health = 550f,
                        HealthRegen = 3.5f,
                        Mana = 232f,
                        ManaRegen = 7f,
                        AttackDamage = 60f,
                        AttackSpeed = 0.658f,
                        Armor = 23f,
                        MagicResist = 30f,

                        HealthGrowth = 103f,
                        HealthRegenGrowth = 0.55f,
                        ManaGrowth = 35f,
                        ManaRegenGrowth = 0.4f,
                        AttackDamageGrowth = 2.35f,
                        AttackSpeedGrowth = 3.3f,
                        ArmorGrowth = 4.6f,
                        MagicResistGrowth = 1.3f,

                        MoveSpeed = 330f,
                        Range = 550f,
                    },
                    Spells = spellFactory.CreateChampionSpells("Vayne"),
                },
                new Champion
                {
                    Name = "Soraka",
                    Stats = new ChampionStats
                    {
                        Health = 605f,
                        HealthRegen = 2.5f,
                        Mana = 425f,
                        ManaRegen = 11.5f,
                        AttackDamage = 50f,
                        AttackSpeed = 0.625f,
                        Armor = 32f,
                        MagicResist = 30f,

                        HealthGrowth = 88f,
                        HealthRegenGrowth = 0.5f,
                        ManaGrowth = 40f,
                        ManaRegenGrowth = 0.4f,
                        AttackDamageGrowth = 3f,
                        AttackSpeedGrowth = 2.14f,
                        ArmorGrowth = 5f,
                        MagicResistGrowth = 1.3f,

                        MoveSpeed = 325f,
                        Range = 550f,
                    },
                    Spells = spellFactory.CreateChampionSpells("Soraka"),
                },
            };
        }
    }
}

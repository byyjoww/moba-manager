namespace Manager.Spells
{
    public class SpellFactory
    {
        public ChampionSpell[] CreateChampionSpells(string championName)
        {
            switch (championName)
            {
                case "Olaf":
                    return CreateOlafSpells();
                case "Jax":
                    return CreateJaxSpells();
                case "Annie":
                    return CreateAnnieSpells();
                case "Vayne":
                    return CreateVayneSpells();
                case "Soraka":
                    return CreateSorakaSpells();
                default:
                    throw new System.ArgumentException($"No champion spells found for '{championName}'.", nameof(championName));
            }
        }

        public SummonerSpell[] CreateSummonerSpells()
        {
            return new SummonerSpell[]
            {
                new SummonerSpell
                {
                    Name = "Teleport",
                    Cooldown = 300f,
                },
                new SummonerSpell
                {
                    Name = "Smite",
                    Cooldown = 15f,
                },
                new SummonerSpell
                {
                    Name = "Ignite",
                    Cooldown = 180f,
                },
                new SummonerSpell
                {
                    Name = "Barrier",
                    Cooldown = 180f,
                },
                new SummonerSpell
                {
                    Name = "Heal",
                    Cooldown = 240f,
                },
            };
        }

        private ChampionSpell[] CreateOlafSpells()
        {
            return new ChampionSpell[]
            {
                new ChampionSpell { Name = "Undertow", Levels = CreateSpellLevels(9f) },
                new ChampionSpell { Name = "Tough It Out", Levels = CreateSpellLevels(16f, 15f, 14f, 13f, 12f) },
                new ChampionSpell { Name = "Reckless Swing", Levels = CreateSpellLevels(11f, 10f, 9f, 8f, 7f) },
                new ChampionSpell { Name = "Ragnarok", Levels = CreateSpellLevels(100f, 90f, 80f) },
            };
        }

        private ChampionSpell[] CreateJaxSpells()
        {
            return new ChampionSpell[]
            {
                new ChampionSpell { Name = "Leap Strike", Levels = CreateSpellLevels(8f, 7.5f, 7f, 6.5f, 6f) },
                new ChampionSpell { Name = "Empower", Levels = CreateSpellLevels(7f, 6f, 5f, 4f, 3f) },
                new ChampionSpell { Name = "Counter Strike", Levels = CreateSpellLevels(17f, 15f, 13f, 11f, 9f) },
                new ChampionSpell { Name = "Grandmaster-at-Arms", Levels = CreateSpellLevels(110f, 100f, 90f) },
            };
        }

        private ChampionSpell[] CreateAnnieSpells()
        {
            return new ChampionSpell[]
            {
                new ChampionSpell { Name = "Disintegrate", Levels = CreateSpellLevels(4f) },
                new ChampionSpell { Name = "Incinerate", Levels = CreateSpellLevels(7f) },
                new ChampionSpell { Name = "Molten Shield", Levels = CreateSpellLevels(10f) },
                new ChampionSpell { Name = "Summon: Tibbers", Levels = CreateSpellLevels(130f, 115f, 100f) },
            };
        }

        private ChampionSpell[] CreateVayneSpells()
        {
            return new ChampionSpell[]
            {
                new ChampionSpell { Name = "Tumble", Levels = CreateSpellLevels(6f, 5f, 4f, 3f, 2f) },
                new ChampionSpell { Name = "Silver Bolts", Levels = CreateSpellLevels(0f) },
                new ChampionSpell { Name = "Condemn", Levels = CreateSpellLevels(20f, 18f, 16f, 14f, 12f) },
                new ChampionSpell { Name = "Final Hour", Levels = CreateSpellLevels(100f, 85f, 70f) },
            };
        }

        private ChampionSpell[] CreateSorakaSpells()
        {
            return new ChampionSpell[]
            {
                new ChampionSpell { Name = "Starcall", Levels = CreateSpellLevels(8f, 7f, 6f, 5f, 4f) },
                new ChampionSpell { Name = "Astral Infusion", Levels = CreateSpellLevels(6f, 5f, 4f, 3f, 2f) },
                new ChampionSpell { Name = "Equinox", Levels = CreateSpellLevels(20f, 19f, 18f, 17f, 16f) },
                new ChampionSpell { Name = "Wish", Levels = CreateSpellLevels(150f, 135f, 120f) },
            };
        }

        private ChampionSpellLevel[] CreateSpellLevels(params float[] cooldowns)
        {
            var levels = new ChampionSpellLevel[cooldowns.Length];
            for (var i = 0; i < cooldowns.Length; i++)
            {
                levels[i] = new ChampionSpellLevel
                {
                    Level = i + 1,
                    Cooldown = cooldowns[i],
                };
            }

            return levels;
        }
    }
}

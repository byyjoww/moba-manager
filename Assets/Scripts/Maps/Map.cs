using Manager.Battles;
using SLS.Core.Logging;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Manager.Maps
{
    public class Map : MonoBehaviour
    {
        [SerializeField] private LogLevel logLevel = default;
        [SerializeField] private Tilemap ground = default;

        private IUnityLogger logger = default;

        private void OnDestroy() => Terminate();

        public void Init()
        {
            var battle = new Battle
            {
                Team1 = new Team
                {
                    Participants = GetParticipants(),
                },
                Team2 = new Team
                {
                    Participants = GetParticipants(),
                },
            };
        }

        public void Terminate()
        {

        }

        private Champion[] CreateChampions()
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
                        AttackDamageGrowth = 0f,
                        AttackSpeedGrowth = 2.7f,
                        ArmorGrowth = 4.2f,
                        MagicResistGrowth = 2.05f,
                        MoveSpeed = 350f,
                        Range = 125f,
                    },
                    Spells = new ChampionSpell[]
                    {
                        new ChampionSpell { Name = "Undertow", Levels = CreateSpellLevels(9f) },
                        new ChampionSpell { Name = "Tough It Out", Levels = CreateSpellLevels(16f, 15f, 14f, 13f, 12f) },
                        new ChampionSpell { Name = "Reckless Swing", Levels = CreateSpellLevels(11f, 10f, 9f, 8f, 7f) },
                        new ChampionSpell { Name = "Ragnarok", Levels = CreateSpellLevels(100f, 90f, 80f) },
                    },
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
                        AttackDamageGrowth = 0f,
                        AttackSpeedGrowth = 3.4f,
                        ArmorGrowth = 4.2f,
                        MagicResistGrowth = 2.05f,
                        MoveSpeed = 350f,
                        Range = 125f,
                    },
                    Spells = new ChampionSpell[]
                    {
                        new ChampionSpell { Name = "Leap Strike", Levels = CreateSpellLevels(8f, 7.5f, 7f, 6.5f, 6f) },
                        new ChampionSpell { Name = "Empower", Levels = CreateSpellLevels(7f, 6f, 5f, 4f, 3f) },
                        new ChampionSpell { Name = "Counter Strike", Levels = CreateSpellLevels(17f, 15f, 13f, 11f, 9f) },
                        new ChampionSpell { Name = "Grandmaster-at-Arms", Levels = CreateSpellLevels(110f, 100f, 90f) },
                    },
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
                        AttackDamageGrowth = 0f,
                        AttackSpeedGrowth = 1.36f,
                        ArmorGrowth = 4f,
                        MagicResistGrowth = 1.3f,
                        MoveSpeed = 335f,
                        Range = 625f,
                    },
                    Spells = new ChampionSpell[]
                    {
                        new ChampionSpell { Name = "Disintegrate", Levels = CreateSpellLevels(4f) },
                        new ChampionSpell { Name = "Incinerate", Levels = CreateSpellLevels(7f) },
                        new ChampionSpell { Name = "Molten Shield", Levels = CreateSpellLevels(10f) },
                        new ChampionSpell { Name = "Summon: Tibbers", Levels = CreateSpellLevels(130f, 115f, 100f) },
                    },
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
                        AttackDamageGrowth = 0f,
                        AttackSpeedGrowth = 3.3f,
                        ArmorGrowth = 4.6f,
                        MagicResistGrowth = 1.3f,
                        MoveSpeed = 330f,
                        Range = 550f,
                    },
                    Spells = new ChampionSpell[]
                    {
                        new ChampionSpell { Name = "Tumble", Levels = CreateSpellLevels(6f, 5f, 4f, 3f, 2f) },
                        new ChampionSpell { Name = "Silver Bolts", Levels = CreateSpellLevels(0f) },
                        new ChampionSpell { Name = "Condemn", Levels = CreateSpellLevels(20f, 18f, 16f, 14f, 12f) },
                        new ChampionSpell { Name = "Final Hour", Levels = CreateSpellLevels(100f, 85f, 70f) },
                    },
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
                        AttackDamageGrowth = 0f,
                        AttackSpeedGrowth = 2.14f,
                        ArmorGrowth = 5f,
                        MagicResistGrowth = 1.3f,
                        MoveSpeed = 325f,
                        Range = 550f,
                    },
                    Spells = new ChampionSpell[]
                    {
                        new ChampionSpell { Name = "Starcall", Levels = CreateSpellLevels(8f, 7f, 6f, 5f, 4f) },
                        new ChampionSpell { Name = "Astral Infusion", Levels = CreateSpellLevels(6f, 5f, 4f, 3f, 2f) },
                        new ChampionSpell { Name = "Equinox", Levels = CreateSpellLevels(20f, 19f, 18f, 17f, 16f) },
                        new ChampionSpell { Name = "Wish", Levels = CreateSpellLevels(150f, 135f, 120f) },
                    },
                },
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

        private PlayerData[] CreatePlayers()
        {
            return new PlayerData[]
            {
                new PlayerData
                {
                    Name = "Byyjoww",
                },
                new PlayerData
                {
                    Name = "Teagaze",
                },
                new PlayerData
                {
                    Name = "Thorggerdon",
                },
                new PlayerData
                {
                    Name = "Gganz",
                },
                new PlayerData
                {
                    Name = "Highfudge",
                },
            };
        }

        private SummonerSpell[] CreateSummonerSpells()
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

        private Participant[] GetParticipants()
        {
            var players = CreatePlayers();
            var champs = CreateChampions();
            var spells = CreateSummonerSpells();
            return new Participant[]
            {
                new Participant
                {
                    Player = players[0],
                    Role = Role.Top,
                    Champion = champs[0],
                    Spell = spells[0],
                },
                new Participant
                {
                    Player = players[1],
                    Role = Role.Top,
                    Champion = champs[1],
                    Spell = spells[1],
                },
                new Participant
                {
                    Player = players[2],
                    Role = Role.Top,
                    Champion = champs[2],
                    Spell = spells[2],
                },
                new Participant
                {
                    Player = players[3],
                    Role = Role.Top,
                    Champion = champs[3],
                    Spell = spells[3],
                },
                new Participant
                {
                    Player = players[4],
                    Role = Role.Top,
                    Champion = champs[4],
                    Spell = spells[4],
                },
            };
        }
    }
}

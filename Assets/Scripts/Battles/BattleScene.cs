using Manager.Champions;
using Manager.Players;
using Manager.Replays;
using Manager.Simulations;
using Manager.Spells;
using SLS.Core.Logging;
using UnityEngine;
using Manager.Maps;
using TMPro;
using System.Collections;
using System.Linq;
using System;

namespace Manager.Battles
{
    public class BattleScene : MonoBehaviour
    {
        [SerializeField] private LogLevel logLevel = default;
        [SerializeField] private MapFactory mapFactory = default;
        [SerializeField] private TMP_Text frameCount = default;

        // player settings
        [SerializeField] private ReplayPlayer.Config replayConfig = new ReplayPlayer.Config();

        private IUnityLogger logger = default;
        private ReplayPlayer player = default;        

        private void Start() => Init();

        private void OnApplicationQuit() => Terminate();

        public void Init()
        {
            logger = new UnityLogger(logLevel);
            player = new ReplayPlayer(logger, this, replayConfig);

            var spellFactory = new SpellFactory();
            var championFactory = new ChampionFactory(spellFactory);
            var playerFactory = new PlayerFactory();
            var battleSimulator = new BattleSimulator(logger);

            var battle = new Battle
            {
                Map = mapFactory.CreateMap(),
                Blue = new Team
                {
                    Participants = GetParticipants(playerFactory, championFactory, spellFactory),
                },
                Red = new Team
                {
                    Participants = GetParticipants(playerFactory, championFactory, spellFactory),
                },
            };

            var simulation = battleSimulator.Simulate(battle);
            player?.Play(simulation);
        }

        public void Terminate()
        {
            player?.Stop();
        }

        private void Update()
        {
            var span = TimeSpan.FromSeconds(Math.Max(0f, player.FrameTime));
            var time = $"{(int)span.TotalMinutes:00}:{span.Seconds:00}";
            frameCount.text = $"{time} ({player.FrameIndex})";
        }

        [ContextMenu("Simulate")]
        private void Simulate()
        {
            var logger = new UnityLogger(logLevel);
            var spellFactory = new SpellFactory();
            var championFactory = new ChampionFactory(spellFactory);
            var playerFactory = new PlayerFactory();
            var battleSimulator = new BattleSimulator(logger);

            var battle = new Battle
            {
                Map = mapFactory.CreateMap(),
                Blue = new Team
                {
                    Participants = GetParticipants(playerFactory, championFactory, spellFactory),
                },
                Red = new Team
                {
                    Participants = GetParticipants(playerFactory, championFactory, spellFactory),
                },
            };

            battleSimulator.Simulate(battle);
        }

        private Participant[] GetParticipants(PlayerFactory playerFactory, ChampionFactory championFactory, SpellFactory spellFactory)
        {
            var players = playerFactory.CreatePlayers();
            var champs = championFactory.CreateChampions();
            var spells = spellFactory.CreateSummonerSpells();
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
                    Role = Role.Jungle,
                    Champion = champs[1],
                    Spell = spells[1],
                },
                new Participant
                {
                    Player = players[2],
                    Role = Role.Mid,
                    Champion = champs[2],
                    Spell = spells[2],
                },
                new Participant
                {
                    Player = players[3],
                    Role = Role.Bot,
                    Champion = champs[3],
                    Spell = spells[3],
                },
                new Participant
                {
                    Player = players[4],
                    Role = Role.Support,
                    Champion = champs[4],
                    Spell = spells[4],
                },
            };
        }

        private void OnValidate()
        {
            mapFactory ??= FindFirstObjectByType<MapFactory>();
        }
    }
}

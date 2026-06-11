using Manager.Battles;

namespace Manager.Players
{
    public class PlayerFactory
    {
        public PlayerData[] CreatePlayers()
        {
            return new PlayerData[]
            {
                new PlayerData
                {
                    Name = "Byyjoww",
                    Performance = CreatePerformance(
                        champion: "Olaf",
                        role: Role.Top,
                        championMastery: 82f,
                        roleMastery: 78f,
                        farming: 71f,
                        precision: 66f,
                        dodging: 70f,
                        reactionTime: 74f,
                        observation: 68f,
                        apm: 72f,
                        positioning: 76f,
                        mental: 78f,
                        focus: 72f,
                        judgement: 74f,
                        communication: 63f,
                        coordination: 70f,
                        calls: 58f,
                        roaming: 61f,
                        kiting: 64f,
                        ego: 57f,
                        traits: PlayerTrait.LaneBully | PlayerTrait.RiskTaker),
                },
                new PlayerData
                {
                    Name = "Teagaze",
                    Performance = CreatePerformance(
                        champion: "Jax",
                        role: Role.Jungle,
                        championMastery: 80f,
                        roleMastery: 84f,
                        farming: 68f,
                        precision: 72f,
                        dodging: 74f,
                        reactionTime: 79f,
                        observation: 83f,
                        apm: 77f,
                        positioning: 76f,
                        mental: 73f,
                        focus: 76f,
                        judgement: 82f,
                        communication: 79f,
                        coordination: 84f,
                        calls: 81f,
                        roaming: 86f,
                        kiting: 68f,
                        ego: 43f,
                        traits: PlayerTrait.ShotCaller | PlayerTrait.Roamer),
                },
                new PlayerData
                {
                    Name = "Thorggerdon",
                    Performance = CreatePerformance(
                        champion: "Annie",
                        role: Role.Mid,
                        championMastery: 77f,
                        roleMastery: 80f,
                        farming: 76f,
                        precision: 83f,
                        dodging: 69f,
                        reactionTime: 72f,
                        observation: 75f,
                        apm: 74f,
                        positioning: 73f,
                        mental: 67f,
                        focus: 70f,
                        judgement: 78f,
                        communication: 70f,
                        coordination: 77f,
                        calls: 73f,
                        roaming: 74f,
                        kiting: 66f,
                        ego: 52f,
                        traits: PlayerTrait.Clutch),
                },
                new PlayerData
                {
                    Name = "Gganz",
                    Performance = CreatePerformance(
                        champion: "Vayne",
                        role: Role.Bot,
                        championMastery: 86f,
                        roleMastery: 82f,
                        farming: 84f,
                        precision: 78f,
                        dodging: 82f,
                        reactionTime: 84f,
                        observation: 70f,
                        apm: 88f,
                        positioning: 79f,
                        mental: 71f,
                        focus: 77f,
                        judgement: 68f,
                        communication: 62f,
                        coordination: 72f,
                        calls: 54f,
                        roaming: 50f,
                        kiting: 91f,
                        ego: 74f,
                        traits: PlayerTrait.Clutch | PlayerTrait.RiskTaker | PlayerTrait.Selfish),
                },
                new PlayerData
                {
                    Name = "Highfudge",
                    Performance = CreatePerformance(
                        champion: "Soraka",
                        role: Role.Support,
                        championMastery: 79f,
                        roleMastery: 83f,
                        farming: 42f,
                        precision: 70f,
                        dodging: 76f,
                        reactionTime: 78f,
                        observation: 86f,
                        apm: 71f,
                        positioning: 85f,
                        mental: 80f,
                        focus: 82f,
                        judgement: 84f,
                        communication: 88f,
                        coordination: 87f,
                        calls: 80f,
                        roaming: 78f,
                        kiting: 65f,
                        ego: 28f,
                        traits: PlayerTrait.ShotCaller | PlayerTrait.Roamer),
                },
            };
        }

        private static PlayerPerformance CreatePerformance(
            string champion,
            Role role,
            float championMastery,
            float roleMastery,
            float farming,
            float precision,
            float dodging,
            float reactionTime,
            float observation,
            float apm,
            float positioning,
            float mental,
            float focus,
            float judgement,
            float communication,
            float coordination,
            float calls,
            float roaming,
            float kiting,
            float ego,
            PlayerTrait traits)
        {
            var performance = PlayerPerformance.CreateDefault();
            performance.Mastery.ChampionMastery[champion] = championMastery;
            performance.Mastery.RoleMastery[role] = roleMastery;
            performance.Mechanics.Farming = farming;
            performance.Mechanics.Precision = precision;
            performance.Mechanics.Dodging = dodging;
            performance.Mechanics.ReactionTime = reactionTime;
            performance.Mechanics.APM = apm;
            performance.Mechanics.Kiting = kiting;
            performance.GameSense.Observation = observation;
            performance.GameSense.Positioning = positioning;
            performance.GameSense.Judgement = judgement;
            performance.GameSense.Roaming = roaming;
            performance.Teamplay.Communication = communication;
            performance.Teamplay.Coordination = coordination;
            performance.Teamplay.Calls = calls;
            performance.Mental.Mental = mental;
            performance.Mental.Focus = focus;
            performance.Mental.Ego = ego;
            performance.Traits = traits;

            return performance;
        }
    }
}

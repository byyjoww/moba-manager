using Manager.Battles;
using System.Collections.Generic;

namespace Manager.Players
{
    public struct PlayerPerformance
    {
        public PlayerMastery Mastery;
        public MechanicalSkill Mechanics;
        public GameSense GameSense;
        public TeamplaySkill Teamplay;
        public MentalSkill Mental;
        public PlayerTrait Traits;

        public float GetChampionMastery(string championName)
        {
            if (Mastery.ChampionMastery == null || string.IsNullOrEmpty(championName))
            {
                return Mastery.DefaultChampionMastery;
            }

            return Mastery.ChampionMastery.TryGetValue(championName, out var mastery)
                ? mastery
                : Mastery.DefaultChampionMastery;
        }

        public float GetRoleMastery(Role role)
        {
            if (Mastery.RoleMastery == null)
            {
                return Mastery.DefaultRoleMastery;
            }

            return Mastery.RoleMastery.TryGetValue(role, out var mastery)
                ? mastery
                : Mastery.DefaultRoleMastery;
        }

        public static PlayerPerformance CreateDefault()
        {
            return new PlayerPerformance
            {
                Mastery = new PlayerMastery
                {
                    DefaultChampionMastery = 55f,
                    DefaultRoleMastery = 55f,
                    ChampionMastery = new Dictionary<string, float>(),
                    RoleMastery = new Dictionary<Role, float>(),
                },
                Mechanics = new MechanicalSkill
                {
                    Farming = 55f,
                    Precision = 55f,
                    Dodging = 55f,
                    ReactionTime = 55f,
                    APM = 55f,
                    Kiting = 55f,
                },
                GameSense = new GameSense
                {
                    Observation = 55f,
                    Positioning = 55f,
                    Judgement = 55f,
                    Roaming = 55f,
                },
                Teamplay = new TeamplaySkill
                {
                    Communication = 55f,
                    Coordination = 55f,
                    Calls = 55f,
                },
                Mental = new MentalSkill
                {
                    Mental = 55f,
                    Focus = 55f,
                    Ego = 45f,
                },
                Traits = PlayerTrait.None,
            };
        }
    }
}

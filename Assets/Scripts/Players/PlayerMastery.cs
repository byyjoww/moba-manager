using Manager.Battles;
using System.Collections.Generic;

namespace Manager.Players
{
    public struct PlayerMastery
    {
        public float DefaultChampionMastery;
        public Dictionary<string, float> ChampionMastery;
        public float DefaultRoleMastery;
        public Dictionary<Role, float> RoleMastery;
    }
}

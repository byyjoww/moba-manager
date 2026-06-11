using Manager.Champions;
using Manager.Players;
using Manager.Spells;

namespace Manager.Battles
{
    public struct Participant
    {
        // player data (comfort picks, stats)
        public IPlayerData Player;
        public Role Role;
        public IChampion Champion;
        public ISpell Spell;
        public bool Anonymous;

        public string Name => Anonymous
            ? Champion.ToString()
            : Player.Name;
    }
}

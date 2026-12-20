using System.Collections.Generic;
using System.Linq;

namespace Game
{
    public class Player
    {
        public string Name { get; private set; }

        public Player(string name)
        {
            Name = name;
        }

        public static bool TryJoin(string playerName, List<Player> players)
        {
            if (players.Any(player => player.Name == playerName))
            {
                return false;
            }

            players.Add(new Player(playerName));
            return true;
        }
    }
}

using System.Collections.Generic;

namespace Game
{
    public class Game
    {
        public List<Player> Players { get; private set; }
        public List<Bet> Bets { get; private set; }
        public Leader Leader { get; set; }
        public List<string> CastResult { get; set; }

        public Game(List<Player> players)
        {
            Players = players;
            Bets = new List<Bet>();
        }
    }
}

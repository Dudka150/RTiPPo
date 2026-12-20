using System.Collections.Generic;

namespace Game
{
    public class Bet
    {
        public Player Bettor { get; private set; }
        public List<string> Symbols { get; private set; }

        public Bet(Player bettor, List<string> symbols)
        {
            Bettor = bettor;
            Symbols = symbols;
        }

        public void Place(Game game)
        {
            game.Bets.Add(this);
        }
    }
}

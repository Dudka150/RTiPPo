using System.Collections.Generic;
using System.Linq;

namespace Game
{
    public static class CastDice
    {
        public const int DiceCount = 3;

        public static List<string> Roll(Game game)
        {
            List<string> result = new List<string>();
            for (int i = 0; i < DiceCount; i++)
            {
                result.Add(Symbols.All[Randomizer.Next(Symbols.All.Count)]);
            }

            game.CastResult = result;
            return result;
        }

        public static int CountMatches(Player player, Game game)
        {
            int matchesCount = 0;
            Bet bet = game.Bets.FirstOrDefault(item => item.Bettor.Name == player.Name);
            if (bet == null)
            {
                return matchesCount;
            }

            List<string> castSymbols = new List<string>(game.CastResult);
            foreach (string symbol in bet.Symbols)
            {
                int countInCast = castSymbols.Count(item => item == symbol);
                if (countInCast > 0)
                {
                    matchesCount += countInCast;
                    castSymbols.RemoveAll(item => item == symbol);
                }
                else
                {
                    matchesCount--;
                }
            }

            return matchesCount;
        }
    }
}

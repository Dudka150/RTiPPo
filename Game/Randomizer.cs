using System;

namespace Game
{
    internal static class Randomizer
    {
        private static readonly Random Random = new Random();

        public static int Next(int maxValue)
        {
            return Random.Next(maxValue);
        }
    }
}

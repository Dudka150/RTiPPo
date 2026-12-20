using System.Collections.Generic;

namespace Game
{
    public static class Symbols
    {
        public const string Crown = "Корона";
        public const string Anchor = "Якорь";
        public const string Diamonds = "Бубны";
        public const string Hearts = "Черви";
        public const string Spades = "Пики";
        public const string Clubs = "Трефы";

        public static readonly List<string> All = new List<string>
        {
            Crown,
            Anchor,
            Diamonds,
            Hearts,
            Spades,
            Clubs
        };
    }
}

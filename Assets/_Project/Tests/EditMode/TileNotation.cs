using System;
using System.Collections.Generic;

namespace Mahjong.Model.Tests
{
    public static class TileNotation
    {
        private const string Winds = "ESWN";
        private const string Dragons = "RGP";

        private static readonly Dictionary<char, TileCategory> Suffixes = new Dictionary<char, TileCategory>
        {
            { 'd', TileCategory.Dots },
            { 'b', TileCategory.Bamboo },
            { 'c', TileCategory.Characters },
            { 'f', TileCategory.Flower },
            { 's', TileCategory.Season }
        };

        public static List<TileKind> Kinds(string notation)
        {
            var kinds = new List<TileKind>();
            var ranks = new List<int>();

            foreach (var symbol in notation)
            {
                if (char.IsWhiteSpace(symbol)) continue;

                if (char.IsDigit(symbol))
                {
                    ranks.Add(symbol - '0');
                }
                else if (Suffixes.TryGetValue(symbol, out var category))
                {
                    foreach (var rank in ranks) kinds.Add(new TileKind(category, rank));
                    ranks.Clear();
                }
                else
                {
                    kinds.Add(Honor(symbol));
                }
            }

            if (ranks.Count > 0) throw new ArgumentException($"Missing suit in '{notation}'");
            return kinds;
        }

        public static TileKind Kind(string notation) => Kinds(notation)[0];

        private static TileKind Honor(char symbol)
        {
            if (symbol == 'J') return new TileKind(TileCategory.Joker, 1);
            if (Winds.IndexOf(symbol) >= 0) return new TileKind(TileCategory.Wind, Winds.IndexOf(symbol) + 1);
            if (Dragons.IndexOf(symbol) >= 0) return new TileKind(TileCategory.Dragon, Dragons.IndexOf(symbol) + 1);
            throw new ArgumentException($"Unknown tile '{symbol}'");
        }
    }
}

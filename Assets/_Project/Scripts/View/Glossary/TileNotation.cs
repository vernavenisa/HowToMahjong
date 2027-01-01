using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // Reads short tile codes such as "345d EEE", with a space between groups.
    public static class TileNotation
    {
        private const string Winds = "ESWN";
        private const string Dragons = "RGP";

        public static IReadOnlyList<IReadOnlyList<TileKind>> Parse(string text) =>
            text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(ParseGroup).ToArray();

        // A pung of a wind or dragon, or a single flower or season.
        public static string Write(TileKind kind)
        {
            const int pungSize = 3;
            switch (kind.Category)
            {
                case TileCategory.Wind: return new string(Winds[kind.Rank - 1], pungSize);
                case TileCategory.Dragon: return new string(Dragons[kind.Rank - 1], pungSize);
                case TileCategory.Flower: return $"{kind.Rank}f";
                case TileCategory.Season: return $"{kind.Rank}s";
                default: throw new ArgumentException($"No short code for {kind}");
            }
        }

        private static IReadOnlyList<TileKind> ParseGroup(string group)
        {
            if (!char.IsDigit(group[0])) return group.Select(HonorOf).ToArray();

            var category = CategoryOf(group[group.Length - 1]);
            return group.Take(group.Length - 1).Select(digit => new TileKind(category, digit - '0')).ToArray();
        }

        private static TileKind HonorOf(char code)
        {
            var wind = Winds.IndexOf(code);
            if (wind >= 0) return new TileKind(TileCategory.Wind, wind + 1);

            var dragon = Dragons.IndexOf(code);
            if (dragon >= 0) return new TileKind(TileCategory.Dragon, dragon + 1);
            throw new FormatException($"Unknown tile code {code}");
        }

        private static TileCategory CategoryOf(char code)
        {
            switch (code)
            {
                case 'd': return TileCategory.Dots;
                case 'b': return TileCategory.Bamboo;
                case 'c': return TileCategory.Characters;
                case 'f': return TileCategory.Flower;
                case 's': return TileCategory.Season;
                default: throw new FormatException($"Unknown tile code {code}");
            }
        }
    }
}

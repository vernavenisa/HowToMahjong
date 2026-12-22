using System;
using Mahjong.Model;

namespace Mahjong.View
{
    public static class TileFaces
    {
        private const int Suited = TileKind.HighestSuitedRank;
        private const int Winds = 3 * Suited;
        private const int Dragons = Winds + 4;
        private const int Flowers = Dragons + 3;
        private const int Seasons = Flowers + 4;

        public static int IndexOf(TileKind kind) => FirstOf(kind.Category) + kind.Rank - 1;

        private static int FirstOf(TileCategory category)
        {
            switch (category)
            {
                case TileCategory.Dots: return 0;
                case TileCategory.Bamboo: return Suited;
                case TileCategory.Characters: return 2 * Suited;
                case TileCategory.Wind: return Winds;
                case TileCategory.Dragon: return Dragons;
                case TileCategory.Flower: return Flowers;
                case TileCategory.Season: return Seasons;
                default: throw new ArgumentOutOfRangeException(nameof(category), category, "This tile has no face yet");
            }
        }
    }
}

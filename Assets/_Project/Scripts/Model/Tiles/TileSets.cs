using System.Collections.Generic;

namespace Mahjong.Model
{
    public static class TileSets
    {
        private const int CopiesPerKind = 4;
        private const int WindCount = 4;
        private const int DragonCount = 3;
        private const int BonusRanks = 4;
        private const int AmericanFlowers = 8;
        private const int AmericanJokers = 8;

        public static TileSetDefinition HongKong(bool includeBonusTiles)
        {
            var counts = SuitsAndHonors();
            if (includeBonusTiles)
            {
                AddRanks(counts, TileCategory.Flower, BonusRanks, 1);
                AddRanks(counts, TileCategory.Season, BonusRanks, 1);
            }

            return new TileSetDefinition(counts);
        }

        public static TileSetDefinition American()
        {
            var counts = SuitsAndHonors();
            AddRanks(counts, TileCategory.Flower, 1, AmericanFlowers);
            AddRanks(counts, TileCategory.Joker, 1, AmericanJokers);
            return new TileSetDefinition(counts);
        }

        private static List<TileCount> SuitsAndHonors()
        {
            var counts = new List<TileCount>();
            AddRanks(counts, TileCategory.Dots, TileKind.HighestSuitedRank, CopiesPerKind);
            AddRanks(counts, TileCategory.Bamboo, TileKind.HighestSuitedRank, CopiesPerKind);
            AddRanks(counts, TileCategory.Characters, TileKind.HighestSuitedRank, CopiesPerKind);
            AddRanks(counts, TileCategory.Wind, WindCount, CopiesPerKind);
            AddRanks(counts, TileCategory.Dragon, DragonCount, CopiesPerKind);
            return counts;
        }

        private static void AddRanks(List<TileCount> counts, TileCategory category, int ranks, int copies)
        {
            for (var rank = 1; rank <= ranks; rank++)
            {
                counts.Add(new TileCount(new TileKind(category, rank), copies));
            }
        }
    }
}

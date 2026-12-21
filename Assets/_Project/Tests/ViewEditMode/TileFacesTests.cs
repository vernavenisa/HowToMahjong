using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class TileFacesTests
    {
        [Test]
        public void EveryHongKongTileHasItsOwnFace()
        {
            var cells = TileSets.HongKong(true).CreateTiles().Select(tile => tile.Kind).Distinct().Select(TileFaces.IndexOf).ToArray();

            CollectionAssert.AreEquivalent(Enumerable.Range(0, 42), cells);
        }

        [TestCase(TileCategory.Dots, 1, 0)]
        [TestCase(TileCategory.Bamboo, 1, 9)]
        [TestCase(TileCategory.Characters, 9, 26)]
        [TestCase(TileCategory.Wind, 1, 27)]
        [TestCase(TileCategory.Dragon, 3, 33)]
        [TestCase(TileCategory.Season, 4, 41)]
        public void FacesFollowTheSheetOrder(TileCategory category, int rank, int expected) =>
            Assert.AreEqual(expected, TileFaces.IndexOf(new TileKind(category, rank)));
    }
}

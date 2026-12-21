using System.Linq;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class TileSetTests
    {
        [Test]
        public void HongKongHas144Tiles() => Assert.AreEqual(144, TileSets.HongKong(true).CreateTiles().Count);

        [Test]
        public void HongKongWithoutBonusHas136Tiles() => Assert.AreEqual(136, TileSets.HongKong(false).CreateTiles().Count);

        [Test]
        public void HongKongBonusTilesAreDistinct() =>
            Assert.AreEqual(8, TileSets.HongKong(true).CreateTiles().Select(t => t.Kind)
                .Where(k => k.Category == TileCategory.Flower || k.Category == TileCategory.Season).Distinct().Count());

        [Test]
        public void AmericanHas152Tiles() => Assert.AreEqual(152, TileSets.American().CreateTiles().Count);

        [Test]
        public void AmericanFlowersAreInterchangeable() =>
            Assert.AreEqual(8, TileSets.American().CreateTiles().Count(t => t.Kind == new TileKind(TileCategory.Flower, 1)));

        [Test]
        public void TileIdsAreUnique()
        {
            var tiles = TileSets.American().CreateTiles();
            Assert.AreEqual(tiles.Count, tiles.Select(t => t.Id).Distinct().Count());
        }

        [Test]
        public void NotationReadsMixedTiles() =>
            CollectionAssert.AreEqual(new[]
            {
                new TileKind(TileCategory.Dots, 1), new TileKind(TileCategory.Dots, 9),
                new TileKind(TileCategory.Wind, 1), new TileKind(TileCategory.Dragon, 3)
            }, TileNotation.Kinds("19d E P"));
    }
}

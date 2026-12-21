using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class WallTests
    {
        [Test]
        public void SameSeedGivesSameOrder() => CollectionAssert.AreEqual(DrawAll(42), DrawAll(42));

        [Test]
        public void DifferentSeedsGiveDifferentOrders() => CollectionAssert.AreNotEqual(DrawAll(1), DrawAll(2));

        [Test]
        public void ShuffleKeepsEveryTile() => Assert.AreEqual(144, DrawAll(7).Distinct().Count());

        [Test]
        public void FrontAndBackDrawFromOppositeEnds()
        {
            var tiles = TileSets.HongKong(true).CreateTiles();
            var wall = new Wall(tiles);

            wall.TryDrawFront(out var front);
            wall.TryDrawBack(out var back);

            Assert.AreEqual(tiles[0], front);
            Assert.AreEqual(tiles[143], back);
            Assert.AreEqual(142, wall.Remaining);
        }

        [Test]
        public void EmptyWallRefusesBothDraws()
        {
            var wall = new Wall(new Tile[0]);

            Assert.IsFalse(wall.TryDrawFront(out _));
            Assert.IsFalse(wall.TryDrawBack(out _));
        }

        private static List<int> DrawAll(ulong seed)
        {
            var wall = Wall.Shuffled(TileSets.HongKong(true), new SeededRandom(seed));
            var ids = new List<int>();
            while (wall.TryDrawFront(out var tile)) ids.Add(tile.Id);
            return ids;
        }
    }
}

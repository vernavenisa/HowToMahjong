using System.Linq;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class TileStripTests
    {
        private const float Tolerance = 0.01f;
        private const float Width = 600;
        private const float LargestTile = 33;
        private const float Gap = 0.4f;

        [Test]
        public void ShortHandsUseTheLargestTile()
        {
            var strip = new TileStrip(new[] { 3, 10, 1 }, Width, LargestTile, Gap);

            Assert.AreEqual(LargestTile, strip.TileWidth, Tolerance);
            Assert.AreEqual(14, strip.Lefts.Count);
            Assert.AreEqual(0, strip.Lefts[0], Tolerance);
            Assert.AreEqual(LargestTile * (1 + Gap), strip.Lefts[3] - strip.Lefts[2], Tolerance);
        }

        [Test]
        public void LongHandsShrinkToFit()
        {
            var strip = new TileStrip(new[] { 8, 4, 4, 4, 4, 1, 1 }, Width, LargestTile, Gap);

            Assert.Less(strip.TileWidth, LargestTile);
            Assert.AreEqual(Width, strip.Lefts.Last() + strip.TileWidth, Tolerance);
        }

        [Test]
        public void EmptyGroupsTakeNoRoom()
        {
            var strip = new TileStrip(new[] { 0, 2, 0, 1 }, Width, LargestTile, Gap);

            CollectionAssert.AreEqual(new[] { 0, LargestTile, LargestTile * (2 + Gap) }, strip.Lefts);
        }
    }
}

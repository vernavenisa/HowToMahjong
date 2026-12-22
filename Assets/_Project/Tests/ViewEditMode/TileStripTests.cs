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
            var strip = new TileStrip(new[] { 3, 3, 2 }, Width, LargestTile, Gap);

            Assert.AreEqual(LargestTile, strip.TileWidth, Tolerance);
            Assert.AreEqual(0, strip.GroupLefts[0], Tolerance);
            Assert.AreEqual(LargestTile * (3 + Gap), strip.GroupLefts[1], Tolerance);
            Assert.AreEqual(LargestTile * (6 + 2 * Gap), strip.GroupLefts[2], Tolerance);
        }

        [Test]
        public void LongHandsShrinkToFit()
        {
            var strip = new TileStrip(new[] { 4, 4, 4, 4, 2, 8 }, Width, LargestTile, Gap);

            Assert.Less(strip.TileWidth, LargestTile);
            Assert.AreEqual(Width, strip.GroupLefts.Last() + 8 * strip.TileWidth, Tolerance);
        }
    }
}

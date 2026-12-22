using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class TapAreaTests
    {
        private const float Tolerance = 0.0001f;

        private static readonly Vector3 TileSize = new Vector3(1f, 1.35f, 0.75f);

        [Test]
        public void BottomStaysWhereItWasWhenTheTileRises()
        {
            const float rise = 0.45f;
            var resting = new TapArea(TileSize, 0, 0.2f, 0.4f);
            var lifted = new TapArea(TileSize, rise, 0.2f, 0.4f);

            Assert.AreEqual(Bottom(resting), Bottom(lifted) + rise, Tolerance);
        }

        [Test]
        public void ReachesPastTheTileAboveAndBelow()
        {
            var area = new TapArea(TileSize, 0, 0.2f, 0.4f);

            Assert.AreEqual(-TileSize.y / 2 - 0.4f, Bottom(area), Tolerance);
            Assert.AreEqual(TileSize.y / 2 + 0.2f, area.Center.y + area.Size.y / 2, Tolerance);
        }

        [Test]
        public void NeverReachesIntoNeighbouringTiles() =>
            Assert.AreEqual(TileSize.x, new TapArea(TileSize, 0.45f, 0.2f, 0.4f).Size.x);

        private static float Bottom(TapArea area) => area.Center.y - area.Size.y / 2;
    }
}

using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class GameTextTests
    {
        [Test]
        public void EveryTileHasItsOwnName()
        {
            var kinds = TileSets.HongKong(true).CreateTiles().Select(tile => tile.Kind).Distinct().ToArray();

            CollectionAssert.AllItemsAreUnique(kinds.Select(GameText.NameOf));
        }

        [TestCase(TileCategory.Bamboo, 3, "3 of bamboo")]
        [TestCase(TileCategory.Wind, 4, "north wind")]
        [TestCase(TileCategory.Dragon, 3, "white dragon")]
        [TestCase(TileCategory.Season, 2, "season 2")]
        public void NamesTiles(TileCategory category, int rank, string expected) =>
            Assert.AreEqual(expected, GameText.NameOf(new TileKind(category, rank)));

        [Test]
        public void ExplainsWhoCalledWhat()
        {
            var tile = new TileKind(TileCategory.Dots, 5);

            Assert.AreEqual("Kai calls pung with Mei's 5 of dots.", GameText.Called("Kai", "Pung", "Mei", tile));
            Assert.AreEqual("Kai calls chow with your 5 of dots.", GameText.Called("Kai", "Chow", GameText.You, tile));
        }

        [Test]
        public void OffersNameTheCalls() => Assert.AreEqual(
            "Claim the 5 of dots? You can call kong or pung.",
            GameText.Offer(new TileKind(TileCategory.Dots, 5), new[] { GameText.Kong, GameText.Pung }));

        [Test]
        public void TellsWhatHappened()
        {
            var tile = new TileKind(TileCategory.Dots, 5);

            Assert.AreEqual("You call pung with Mei's 5 of dots.", GameText.Called(GameText.You, "Pung", "Mei", tile));
            Assert.AreEqual("Mei discarded the 5 of dots.", GameText.Discarded("Mei", tile));
            Assert.AreEqual("Kai is the dealer and goes first.", GameText.DealerStarts("Kai"));
            Assert.AreEqual("You are the dealer and go first.", GameText.DealerStarts(GameText.You));
        }

        [Test]
        public void SignsPointChanges()
        {
            Assert.AreEqual("+8", GameText.Signed(8));
            Assert.AreEqual("0", GameText.Signed(0));
            Assert.AreEqual("-4", GameText.Signed(-4));
        }
    }
}

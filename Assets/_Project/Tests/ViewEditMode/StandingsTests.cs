using System.Linq;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class StandingsTests
    {
        private static readonly string[] Names = { GameText.You, "Mei", "Kai", "Lin" };

        [Test]
        public void HandRowsShowTheChangeAndTheNewScore()
        {
            var rows = Standings.AfterHand(Names, new[] { -8, 24, -8, -8 }, new[] { 10, 24, -30, -4 });

            CollectionAssert.AreEqual(new[] { "You", "-8", "10" }, rows[0]);
            CollectionAssert.AreEqual(new[] { "Mei", "+24", "24" }, rows[1]);
        }

        [Test]
        public void FinalRowsAreRankedAndTiesShareAPlace()
        {
            var rows = Standings.Final(Names, new[] { 8, -20, 8, 4 });

            CollectionAssert.AreEqual(new[] { "You", "Kai", "Lin", "Mei" }, rows.Select(row => row[1]));
            CollectionAssert.AreEqual(new[] { "1st", "1st", "3rd", "4th" }, rows.Select(row => row[0]));
        }

        [TestCase(new[] { 9, 1, 2, 3 }, "You won the match!")]
        [TestCase(new[] { 9, 9, 2, 3 }, "You tied for 1st")]
        [TestCase(new[] { 1, 9, 2, 3 }, "You finished 4th")]
        [TestCase(new[] { 2, 9, 2, 3 }, "You tied for 3rd")]
        public void TitleSaysHowThePlayerDid(int[] scores, string expected) =>
            Assert.AreEqual(expected, Standings.TitleFor(0, scores));
    }
}

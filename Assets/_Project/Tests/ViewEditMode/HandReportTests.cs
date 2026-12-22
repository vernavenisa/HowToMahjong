using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class HandReportTests
    {
        private const int Minimum = HongKongOptions.DefaultMinimumFaan;

        private static readonly PatternGuide Guide = new PatternGuide(HongKongPatternText.Entries);
        private static readonly string[] Names = { GameText.You, "Mei", "Kai", "Lin" };

        [Test]
        public void EveryPatternIsExplained()
        {
            foreach (var id in HongKongPatterns.AllIds)
            {
                Assert.IsNotEmpty(Guide.NameOf(id), id);
                Assert.IsNotEmpty(Guide.MeaningOf(id), id);
            }

            CollectionAssert.AreEquivalent(HongKongPatterns.AllIds, HongKongPatternText.Entries.Select(entry => entry.Id));
            CollectionAssert.AllItemsAreUnique(HongKongPatternText.Entries.Select(entry => entry.Name));
        }

        [Test]
        public void ListsEachPatternWithItsFaan()
        {
            var report = Report(new ScoreResult(4, 4, new[]
            {
                new ScoredPattern(HongKongPatterns.AllTriplets, 3),
                new ScoredPattern(HongKongPatterns.SelfDraw, 1)
            }, new SkippedPattern[0]));

            CollectionAssert.AreEqual(new[] { "All pungs", "Self-draw" }, report.Patterns.Select(row => row[0]));
            CollectionAssert.AreEqual(new[] { "3", "1" }, report.Patterns.Select(row => row.Last()));
            Assert.AreEqual("4 faan", report.Total);
            StringAssert.Contains("3 faan", report.Note);
        }

        [Test]
        public void ExplainsPatternsCountedInsideAnother()
        {
            var report = Report(new ScoreResult(4, 4,
                new[] { new ScoredPattern(HongKongPatterns.SevenPairs, 4) },
                new[] { new SkippedPattern(HongKongPatterns.ConcealedHand, HongKongPatterns.SevenPairs) }));

            StringAssert.Contains("Concealed hand (part of Seven pairs)", report.Note);
        }

        [Test]
        public void ExplainsTheLimit()
        {
            var report = Report(new ScoreResult(10, 13, new[] { new ScoredPattern(HongKongPatterns.AllOneSuit, 13) }, new SkippedPattern[0]));

            Assert.AreEqual("10 faan", report.Total);
            StringAssert.Contains("13", report.Note);
            StringAssert.Contains("limit", report.Note);
        }

        [TestCase(1, new[] { 0, 32, -32, 0 }, false, "Kai gave up the winning tile and pays all 32 points.")]
        [TestCase(1, new[] { -32, 32, 0, 0 }, false, "You gave up the winning tile and pay all 32 points.")]
        [TestCase(1, new[] { -16, 48, -16, -16 }, true, "Mei drew the winning tile, so everyone else pays 16 points.")]
        [TestCase(0, new[] { 48, -16, -16, -16 }, true, "You drew the winning tile, so everyone else pays 16 points.")]
        [TestCase(1, new[] { -8, 32, -16, -8 }, false, "You pay 8 points, Kai pays 16 points, Lin pays 8 points.")]
        public void ExplainsWhoPays(int winner, int[] payments, bool isSelfDrawn, string expected)
        {
            var tile = Dot(50, 2);
            var win = Win(winner, tile, isSelfDrawn ? new[] { tile } : new[] { Dot(51, 2) }, new Meld[0], payments, AnyScore);

            Assert.AreEqual(expected, HandReport.For(win, new Tile[0], Names, Guide, Minimum).Payment);
        }

        [TestCase(0, "You win!")]
        [TestCase(2, "Kai wins")]
        public void NamesTheWinner(int seat, string expected)
        {
            var win = Win(seat, Dot(1, 1), new Tile[0], new Meld[0], new int[4], AnyScore);

            Assert.AreEqual(expected, HandReport.For(win, new Tile[0], Names, Guide, Minimum).Title);
        }

        [Test]
        public void ShowsTheWholeHandWithTheWinningTileLast([Values] bool isSelfDrawn)
        {
            var winning = Dot(1, 1);
            var hand = new List<Tile> { Dot(9, 9), Dot(3, 3) };
            if (isSelfDrawn) hand.Insert(0, winning);
            var meld = new Meld(MeldType.Group, new TileKind(TileCategory.Dots, 5), Enumerable.Range(20, 3).Select(id => Dot(id, 5)).ToArray(), true, 2);
            var flower = new Tile(90, new TileKind(TileCategory.Flower, 1));

            var report = HandReport.For(Win(1, winning, hand, new[] { meld }, new int[4], AnyScore), new[] { flower }, Names, Guide, Minimum);

            CollectionAssert.AreEqual(new[] { 1, 3, 2, 1 }, report.Tiles.Select(group => group.Count));
            CollectionAssert.AreEqual(new[] { 3, 9 }, report.Tiles[2].Select(kind => kind.Rank));
            Assert.AreEqual(winning.Kind, report.Tiles.Last().Single());
        }

        [Test]
        public void EveryRealWinAddsUp()
        {
            var wins = new List<HandWonEvent>();
            var hands = TestHands.Play(
                60,
                engine => engine.Subscribe(0, gameEvent => { if (gameEvent is HandWonEvent won) wins.Add(won); }),
                _ => { }).Count();

            Assert.AreEqual(60, hands);
            Assert.Greater(wins.Count, 0);
            foreach (var win in wins)
            {
                var report = HandReport.For(win, new Tile[0], Names, Guide, Minimum);
                Assert.AreEqual(win.Score.UncappedTotal, report.Patterns.Sum(row => int.Parse(row.Last())));
                Assert.AreEqual(14 + win.Melds.Count(meld => meld.Size == 4), report.Tiles.Sum(group => group.Count));
                StringAssert.DoesNotContain("hk.", report.Note);
            }
        }

        private static readonly ScoreResult AnyScore = new ScoreResult(3, 3, new[] { new ScoredPattern(HongKongPatterns.AllTriplets, 3) }, new SkippedPattern[0]);

        private static HandReport Report(ScoreResult score) =>
            HandReport.For(Win(1, Dot(1, 1), new Tile[0], new Meld[0], new int[4], score), new Tile[0], Names, Guide, Minimum);

        private static HandWonEvent Win(int seat, Tile tile, IReadOnlyList<Tile> hand, Meld[] melds, int[] payments, ScoreResult score) =>
            new HandWonEvent(seat, tile, hand, melds, score, payments);

        private static Tile Dot(int id, int rank) => new Tile(id, new TileKind(TileCategory.Dots, rank));
    }
}

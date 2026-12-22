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
            }, new SkippedPattern[0], AnyReading));

            CollectionAssert.AreEqual(new[] { "All pungs", "Self-draw" }, report.Patterns.Select(row => row[0]));
            CollectionAssert.AreEqual(new[] { "3", "1" }, report.Patterns.Select(row => row.Last()));
            Assert.AreEqual("Total: 4 faan", report.Total);
            StringAssert.Contains("3 faan", report.Note);
        }

        [Test]
        public void ExplainsPatternsCountedInsideAnother()
        {
            var report = Report(new ScoreResult(4, 4,
                new[] { new ScoredPattern(HongKongPatterns.SevenPairs, 4) },
                new[] { new SkippedPattern(HongKongPatterns.ConcealedHand, HongKongPatterns.SevenPairs) }, AnyReading));

            StringAssert.Contains("Concealed hand (part of Seven pairs)", report.Note);
        }

        [Test]
        public void ExplainsTheLimit()
        {
            var report = Report(new ScoreResult(10, 13, new[] { new ScoredPattern(HongKongPatterns.AllOneSuit, 13) }, new SkippedPattern[0], AnyReading));

            Assert.AreEqual("Total: 10 faan", report.Total);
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
        public void LimitHandsSayTheyNeedNothingElse()
        {
            var melds = Enumerable.Range(1, 3).Select(rank => Pung(rank * 10, new TileKind(TileCategory.Wind, rank))).ToArray();
            var concealed = Enumerable.Repeat(new TileKind(TileCategory.Wind, 4), 3).Concat(Enumerable.Repeat(new TileKind(TileCategory.Dots, 1), 2)).ToArray();
            var context = new HongKongWinContext(Wind.East, Wind.East, concealed[0], new TileKind[0], isSelfDraw: true);
            var score = new HongKongScorer(10).Score(new HongKongHandEvaluator(false).GetReadings(concealed, melds), context);

            var win = Win(1, new Tile(1, concealed[0]), new Tile[0], melds, new int[4], score);
            var report = HandReport.For(win, new Tile[0], Names, Guide, Minimum);

            Assert.AreEqual("Great winds", report.Patterns.Single()[0]);
            Assert.AreEqual(GameText.LimitHand, report.Note);
        }

        [Test]
        public void SeveralWinnersAreNumbered()
        {
            var win = Win(1, Dot(1, 1), new Tile[0], new Meld[0], new[] { 0, 32, -32, 0 }, AnyScore);

            var report = HandReport.For(win, new Tile[0], Names, Guide, Minimum, 2, 3);

            Assert.AreEqual("Mei wins (2 of 3)", report.Title);
            Assert.AreEqual("For this win: Kai gave up the winning tile and pays all 32 points.", report.Payment);
        }

        [Test]
        public void DrawsHaveNoHandOrPayment()
        {
            var report = HandReport.Draw();

            Assert.AreEqual(GameText.DrawTitle, report.Title);
            Assert.IsEmpty(report.Hand.Groups);
            Assert.IsEmpty(report.Patterns);
            Assert.IsEmpty(report.Payment);
        }

        [Test]
        public void MissingTextFallsBackToTheId()
        {
            var guide = new PatternGuide(new PatternEntry[0]);

            Assert.AreEqual("hk.unknown", guide.NameOf("hk.unknown"));
            Assert.IsEmpty(guide.MeaningOf("hk.unknown"));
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
                StringAssert.DoesNotContain("hk.", report.Note);
            }
        }

        private static readonly HandReading AnyReading = new HandReading(
            HandForm.ThirteenOrphans, new ReadingSet[0], null, new[] { new TileKind(TileCategory.Dots, 1), new TileKind(TileCategory.Dots, 2) });

        private static readonly ScoreResult AnyScore = new ScoreResult(3, 3, new[] { new ScoredPattern(HongKongPatterns.AllTriplets, 3) }, new SkippedPattern[0], AnyReading);

        private static HandReport Report(ScoreResult score) =>
            HandReport.For(Win(1, Dot(1, 1), new Tile[0], new Meld[0], new int[4], score), new Tile[0], Names, Guide, Minimum);

        private static HandWonEvent Win(int seat, Tile tile, IReadOnlyList<Tile> hand, Meld[] melds, int[] payments, ScoreResult score) =>
            new HandWonEvent(seat, tile, hand, melds, score, payments);

        private static Meld Pung(int firstId, TileKind kind) =>
            new Meld(MeldType.Group, kind, Enumerable.Range(firstId, 3).Select(id => new Tile(id, kind)).ToArray(), true, 2);

        private static Tile Dot(int id, int rank) => new Tile(id, new TileKind(TileCategory.Dots, rank));
    }
}

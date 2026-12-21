using System.Linq;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongScorerTests
    {
        private const int Limit = 10;
        private const string OtherFlower = "3f";
        private const string BasePair = "55b";
        private const string BaseMelds = "123d 456b 789c 234d";
        private const string ConcealedTriplets = "111d 333b 555c 777d 22b";

        [TestCase("55b", "123d 456b 789c 234d", 1)]
        [TestCase("123d 456b 789c 234d 55b", "", 2)]
        [TestCase("22b", "111d 333b 555c 777d", 3)]
        [TestCase("22d", "123d 456d 789d NNN", 3)]
        [TestCase("99c", "111d 999b 111c NNN", 4)]
        [TestCase("PP", "RRR GGG 123d 456b", 5)]
        [TestCase("33d", "123d 456d 789d 222d", 7)]
        [TestCase("55b", "RRR GGG PPP 123d", 8)]
        [TestCase("NN", "EEE SSS WWW 123d", 9)]
        [TestCase("22d", "EEE SSS WWW NNN", 10)]
        [TestCase("PP", "EEE SSS RRR GGG", 10)]
        [TestCase("11c", "111d 999d 111b 999b", 10)]
        [TestCase("22b", "1111d 3333b 5555c 7777d", 10)]
        [TestCase("1112345678999d 5d", "", 10)]
        [TestCase("19d 19b 19c ESWN RGP E", "", 10)]
        [TestCase("111222333d 456b 99c", "", 2)]
        public void ScoresHand(string concealed, string melds, int expected) => Assert.AreEqual(expected, Faan(concealed, melds));

        [Test]
        public void SevenPairsScoreWithSuitPatterns()
        {
            Assert.AreEqual(4, Faan("1133557799d 22b 44c", ""));
            Assert.AreEqual(11, Score("1133557799d 22d 44d", "", Context()).UncappedTotal);
        }

        [Test]
        public void NoBonusTilesScores() => Assert.AreEqual(2, BaseFaan(Context(bonus: "")));

        [Test]
        public void NoBonusIgnoredWhenBonusOff() => Assert.AreEqual(1, BaseFaan(Context(bonus: "", bonusTilesInPlay: false)));

        [Test]
        public void OwnFlowerAndSeasonScore() => Assert.AreEqual(3, BaseFaan(Context(bonus: "2f 2s")));

        [Test]
        public void AllFlowersReplaceOwnFlower() => Assert.AreEqual(3, BaseFaan(Context(bonus: "1234f")));

        [Test]
        public void SelfDrawScores() => Assert.AreEqual(2, BaseFaan(Context(isSelfDraw: true)));

        [Test]
        public void KongReplacementAddsToSelfDraw() => Assert.AreEqual(3, BaseFaan(Context(isSelfDraw: true, kongStreak: 1)));

        [Test]
        public void DoubleKongReplacesSelfDraw() => Assert.AreEqual(9, BaseFaan(Context(isSelfDraw: true, kongStreak: 2)));

        [Test]
        public void LastTileScores() => Assert.AreEqual(2, BaseFaan(Context(isLastTile: true)));

        [Test]
        public void RobbingKongScores() => Assert.AreEqual(2, BaseFaan(Context(isRobbingKong: true)));

        [Test]
        public void HeavenlyAndEarthlyScoreLimit()
        {
            Assert.AreEqual(Limit, BaseFaan(Context(isSelfDraw: true, isHeavenly: true)));
            Assert.AreEqual(Limit, BaseFaan(Context(isEarthly: true)));
        }

        [Test]
        public void DoubleWindScoresTwice() =>
            Assert.AreEqual(2, Score("55d", "EEE 123d 456b 789c", Context(seatWind: Wind.East)).Total);

        [Test]
        public void SelfDrawnConcealedTriplets() =>
            Assert.AreEqual(9, Score(ConcealedTriplets, "", Context(isSelfDraw: true, winning: "7d")).Total);

        [Test]
        public void ConcealedTripletsWonOnPair() =>
            Assert.AreEqual(8, Score(ConcealedTriplets, "", Context(winning: "2b")).Total);

        [Test]
        public void TripletFinishedByDiscardIsNotConcealed() =>
            Assert.AreEqual(4, Score(ConcealedTriplets, "", Context(winning: "7d")).Total);

        [Test]
        public void TotalIsCapped()
        {
            var score = Score("123456789d 345d 99d", "", Context(bonus: "", isSelfDraw: true));

            Assert.AreEqual(Limit, score.Total);
            Assert.AreEqual(11, score.UncappedTotal);
        }

        [Test]
        public void IncludedPatternsAreReported()
        {
            var skipped = Score("PP", "RRR GGG 123d 456b", Context()).Skipped.Single();

            Assert.AreEqual(HongKongPatterns.DragonSet, skipped.Id);
            Assert.AreEqual(HongKongPatterns.SmallDragons, skipped.IncludedIn);
        }

        [Test]
        public void LimitHandReportsEverythingElseAsIncluded()
        {
            var score = Score("PP", "EEE SSS RRR GGG", Context());

            Assert.AreEqual(HongKongPatterns.AllHonors, score.Awarded.Single().Id);
            Assert.IsTrue(score.Skipped.Any(skipped => skipped.Id == HongKongPatterns.RoundWind));
            Assert.IsTrue(score.Skipped.All(skipped => skipped.IncludedIn == HongKongPatterns.AllHonors));
        }

        [Test]
        public void IncompleteHandHasNoScore() => Assert.IsNull(Score("123d 456b 789c 234d 5b 6b", "", Context()));

        [Test]
        public void PatternIdsAreUnique() => CollectionAssert.AllItemsAreUnique(HongKongPatterns.AllIds);

        private static int BaseFaan(HongKongWinContext context) => Score(BasePair, BaseMelds, context).Total;

        private static int Faan(string concealed, string melds) => Score(concealed, melds, Context()).Total;

        private static ScoreResult Score(string concealed, string melds, HongKongWinContext context)
        {
            var readings = new HongKongHandEvaluator(true).GetReadings(TileNotation.Kinds(concealed), TestMelds.Exposed(melds));
            return new HongKongScorer(Limit).Score(readings, context);
        }

        private static HongKongWinContext Context(
            Wind seatWind = Wind.South,
            string bonus = OtherFlower,
            string winning = "5b",
            bool bonusTilesInPlay = true,
            bool isSelfDraw = false,
            bool isLastTile = false,
            bool isRobbingKong = false,
            int kongStreak = 0,
            bool isHeavenly = false,
            bool isEarthly = false) =>
            new HongKongWinContext(seatWind, Wind.East, TileNotation.Kind(winning), TileNotation.Kinds(bonus),
                bonusTilesInPlay, isSelfDraw, isLastTile, isRobbingKong, kongStreak, isHeavenly, isEarthly);
    }
}

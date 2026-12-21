using System.Collections.Generic;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HandAnalyzerTests
    {
        private const string TwoSidedWait = "123d 456b 789c 99d 45b";

        private static readonly HongKongOptions NoMinimum = new HongKongOptions(minimumFaan: 0);

        [Test]
        public void ListsHelpfulTilesAndCopiesLeft()
        {
            var best = Sequences(Estimate(TwoSidedWait, options: NoMinimum));

            Assert.AreEqual(1, best.TilesAway);
            CollectionAssert.AreEquivalent(new[] { "Bamboo 3 x4", "Bamboo 6 x3" }, Describe(best));
        }

        [Test]
        public void TileWithNoCopiesLeftIsNotHelpful()
        {
            var best = Sequences(Estimate(TwoSidedWait, seen: "3333b", options: NoMinimum));

            CollectionAssert.AreEquivalent(new[] { "Bamboo 6 x3" }, Describe(best));
        }

        [Test]
        public void HandThatCannotReachTheMinimumHasNoPlan() =>
            Assert.IsEmpty(Estimate("99d 45b", "123d 456b 789c"));

        [Test]
        public void ForgettingTheMinimumKeepsThePlan() =>
            Assert.IsNotEmpty(Estimate("99d 45b", "123d 456b 789c", respectsMinimum: false));

        [Test]
        public void HandOneFaanShortCanStillWinBySelfDraw()
        {
            var best = Estimate("99d 45b", "123d 456b 789c", bonus: "2f")[0];

            Assert.IsTrue(best.NeedsSelfDraw);
            Assert.AreEqual(3, best.Faan);
        }

        [Test]
        public void SuitedHandAimsForOneSuit()
        {
            var best = Estimate("124568d 99d EE N 3b 7c")[0];

            Assert.AreEqual(HongKongPatterns.MixedOneSuit, best.Plan.Id);
            Assert.AreEqual(1, best.Plan.Suits);
        }

        [Test]
        public void ExposedSetsRuleOutPlansTheyDoNotFit()
        {
            var plans = Estimate("124568d 99d E", "123b", options: NoMinimum).Select(estimate => estimate.Plan).ToArray();

            Assert.IsFalse(plans.Any(plan => plan.Shape == SetShape.Groups));
            Assert.IsFalse(plans.Any(plan => plan.Suits == 1));
        }

        [Test]
        public void DragonPairOffersAScoringSet()
        {
            var estimates = Estimate("RR 99d 23b", "123d 456b 789c", options: new HongKongOptions(minimumFaan: 1));

            Assert.IsTrue(estimates.Any(estimate => estimate.Plan.RequiredHonors != 0 && estimate.Faan == 1));
        }

        [Test]
        public void DragonPairOffersNothingWhenTheOthersAreGone()
        {
            var estimates = Estimate("RR 123456d 78d 5b 7b 2c", seen: "RR", options: NoMinimum);

            Assert.IsTrue(estimates.All(estimate => estimate.Plan.RequiredHonors == 0));
        }

        [Test]
        public void MissingTilesThatAreGoneMakeAHandFurtherAway()
        {
            const string hand = "12d 456b 789c 234c 55b";

            Assert.AreEqual(1, Sequences(Estimate(hand, options: NoMinimum)).TilesAway);
            Assert.AreEqual(3, Sequences(Estimate(hand, seen: "3333d", options: NoMinimum)).TilesAway);
        }

        [Test]
        public void ThirteenOrphansWaitsOnEveryOrphan()
        {
            var best = Estimate("19d 19b 19c ESWN RGP")[0];

            Assert.AreEqual(HongKongPatterns.ThirteenOrphans, best.Plan.Id);
            Assert.AreEqual(13, best.HelpfulTiles.Count);
            Assert.AreEqual(10, best.Faan);
        }

        [Test]
        public void SevenPairsIsPlannedOnlyWhenAllowed()
        {
            const string hand = "1133d 5577b 99c 22b 4c";

            Assert.IsFalse(Estimate(hand).Any(estimate => estimate.Plan.Id == HongKongPatterns.SevenPairs));
            Assert.AreEqual(HongKongPatterns.SevenPairs, Estimate(hand, options: new HongKongOptions(allowSevenPairs: true))[0].Plan.Id);
        }

        [Test]
        public void WinChanceFallsAsTheWallRunsDown()
        {
            var early = Estimate(TwoSidedWait, wall: 60, options: NoMinimum)[0].WinChance;
            var late = Estimate(TwoSidedWait, wall: 8, options: NoMinimum)[0].WinChance;
            var empty = Estimate(TwoSidedWait, wall: 0, options: NoMinimum)[0].WinChance;

            Assert.That(early, Is.InRange(late, 1.0));
            Assert.That(late, Is.GreaterThan(0));
            Assert.That(empty, Is.EqualTo(0));
        }

        private static PlanEstimate Sequences(IEnumerable<PlanEstimate> estimates) =>
            estimates.First(estimate => estimate.Plan.Id == HongKongPatterns.AllSequences);

        private static IEnumerable<string> Describe(PlanEstimate estimate) =>
            estimate.HelpfulTiles.Select(helpful => $"{helpful.Kind} x{helpful.Copies}");

        private static IReadOnlyList<PlanEstimate> Estimate(
            string concealed,
            string melds = "",
            string bonus = "3f",
            string seen = "",
            int wall = 60,
            bool respectsMinimum = true,
            HongKongOptions options = null)
        {
            var hand = TileNotation.Kinds(concealed);
            var exposed = TestMelds.Exposed(melds);
            var visible = TileCounts.From(hand.Concat(exposed.SelectMany(meld => meld.Tiles).Select(tile => tile.Kind)).Concat(TileNotation.Kinds(seen)));
            var situation = new HandSituation(exposed, TileNotation.Kinds(bonus), Wind.South, Wind.East, visible, wall, respectsMinimum);
            return new HandAnalyzer(options ?? new HongKongOptions()).Estimate(TileCounts.From(hand), situation);
        }
    }
}

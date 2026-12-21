using System.Collections.Generic;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongStrategyTests
    {
        private const int Seat = 1;

        private static readonly AiProfile Careful = Profile();

        [Test]
        public void TakesAWin()
        {
            var table = new TestTable().Hand(Seat, "123d 456b 789c 99c 345b");
            var actions = table.DiscardActions(Seat).Append(new DeclareWinAction(Seat)).ToArray();

            Assert.IsInstanceOf<DeclareWinAction>(Rank(table, actions, Careful)[0].Action);
        }

        [Test]
        public void DiscardsLoneHonorsBeforeBreakingRuns()
        {
            var table = new TestTable().Hand(Seat, "123d 456b 78c 99c 34b N W");

            Assert.AreEqual(TileCategory.Wind, TopDiscard(table, Careful).Category);
        }

        [Test]
        public void AvoidsADeadWaitOnlyWhenCountingTiles()
        {
            var table = new TestTable().Hand(Seat, "123d 789d 456c 22c 357b").Discards(0, "666b").Discards(2, "6b");

            Assert.AreEqual(TileNotation.Kind("7b"), TopDiscard(table, Careful));

            var guesses = Rank(table, table.DiscardActions(Seat), Profile(countsVisibleTiles: false));
            Assert.AreEqual(ScoreOf(guesses, "7b"), ScoreOf(guesses, "3b"), 0.0001);
        }

        [Test]
        public void ClaimsADragonPungThatHelps()
        {
            var table = new TestTable().Hand(Seat, "RR 123d 456d 78d 99d N").Offer(0, "R");

            Assert.IsInstanceOf<ClaimMeldAction>(RankClaim(table, Careful).Action);
        }

        [Test]
        public void OnlyAnEagerPlayerClaimsAPungThatRuinsTheHand()
        {
            var table = new TestTable().Hand(Seat, "55b 12d 456c 78c 99c 1b 9b").Offer(0, "5b");
            var eager = Profile(claimEagerness: 1.5, valueWeight: 0);

            Assert.IsInstanceOf<PassAction>(RankClaim(table, Careful).Action);
            Assert.IsInstanceOf<ClaimMeldAction>(RankClaim(table, eager, new HandMemory(false)).Action);
        }

        [Test]
        public void PrefersTheSaferOfTwoEqualDiscards()
        {
            var table = new TestTable(20).Hand(Seat, "123c 456c 789c 99c 5d 5b").Exposed(2, "111d 333d 777d");

            Assert.AreEqual(TileNotation.Kind("5b"), TopDiscard(table, Careful));

            var unaware = Rank(table, table.DiscardActions(Seat), Profile(defenceWeight: 0));
            Assert.AreEqual(ScoreOf(unaware, "5d"), ScoreOf(unaware, "5b"), 0.0001);
        }

        [Test]
        public void RecentDiscardsMakeATileSafer()
        {
            var table = new TestTable(20).Hand(Seat, "123c 456c 789c 99c 5b 5d")
                .Exposed(2, "111d EEE 777b").Discards(2, "5b").Discards(3, "5d");

            Assert.AreEqual(TileNotation.Kind("5b"), TopDiscard(table, Careful));
        }

        [Test]
        public void LeaderTakesFewerRisksInTheLastRound()
        {
            var scores = new[] { 0, 100, -50, -50 };
            var early = DangerOf(new TestTable(20, Wind.East, scores));
            var late = DangerOf(new TestTable(20, Wind.North, scores));

            Assert.Greater(late, early);
        }

        [Test]
        public void KeepsItsPlanUnlessAnotherIsClearlyBetter()
        {
            var table = new TestTable().Hand(Seat, "1234568d 99d RR 34b 7c");
            var actions = table.DiscardActions(Seat);
            var fresh = Rank(table, actions, Careful);
            var other = fresh.First(scored => scored.PlanKey != fresh[0].PlanKey).PlanKey;

            var loyal = Rank(table, actions, Profile(planLoyalty: 20), new HandMemory(true) { CommittedPlan = other });

            Assert.AreEqual(other, loyal[0].PlanKey);
        }

        [Test]
        public void KnowsWhenADiscardBreaksAFinishedSet()
        {
            var table = new TestTable().Hand(Seat, "123d 456b 78c 99c 34b N W");
            var ranked = Rank(table, table.DiscardActions(Seat), Careful);

            Assert.IsTrue(ranked.Single(scored => IsDiscard(scored, "2d")).BreaksFinishedSet);
            Assert.IsFalse(ranked.Single(scored => IsDiscard(scored, "N")).BreaksFinishedSet);
        }

        [Test]
        public void KeepsImprovingACompleteHandBelowTheMinimum()
        {
            var table = new TestTable().Hand(Seat, "123d 456d 789d 99d 234b").Bonus(Seat, "3f");
            var top = Rank(table, table.DiscardActions(Seat), Careful, options: new HongKongOptions(minimumFaan: 4))[0];

            Assert.AreEqual(TileCategory.Bamboo, ((DiscardAction)top.Action).Tile.Kind.Category);
            Assert.GreaterOrEqual(top.Reasons.Single(reason => reason.Id == ReasonIds.Plan).Value, 4);
        }

        [Test]
        public void KeepsFinishedSetsWhenTheHandCannotFinishInTime([Values(0, 1)] int level)
        {
            var profile = new[] { AiProfiles.Beginner, AiProfiles.Casual }[level];
            var table = new TestTable(3).Hand(Seat, "123d 5d 14b 58b 2c 6c 9c ENW");

            Assert.IsFalse(Rank(table, table.DiscardActions(Seat), profile)[0].BreaksFinishedSet);
        }

        [Test]
        public void DropsThirteenOrphansWhenATileIsGone()
        {
            var table = new TestTable().Hand(Seat, "19d 19b 19c ESW RGP E 5d").Discards(0, "NN").Discards(2, "NN");
            var ranked = Rank(table, table.DiscardActions(Seat), Careful);

            Assert.IsFalse(ranked.SelectMany(scored => scored.Reasons).Any(reason => reason.Subject == HongKongPatterns.ThirteenOrphans));
        }

        [Test]
        public void AddedKongCarriesTheRiskOfBeingRobbed()
        {
            var table = new TestTable(20).Hand(Seat, "5d 123c 456c 7c 9c 9b 9b").Exposed(Seat, "555d").Exposed(2, "111d 333d 777d");
            var kong = new PlayerAction[] { new DeclareKongAction(Seat, TileNotation.Kind("5d")) };

            var risky = Rank(table, kong, Careful)[0];
            var unaware = Rank(table, kong, Profile(defenceWeight: 0))[0];

            Assert.Less(risky.Score, unaware.Score);
            Assert.IsTrue(risky.Reasons.Any(reason => reason.Id == ReasonIds.RiskPercent && reason.Value > 0));
        }

        [Test]
        public void ReportedRiskIsNeverZero()
        {
            var table = new TestTable().Hand(Seat, "123d 456b 78c 99c 34b N W").Discards(0, "NNN");
            var risks = Rank(table, table.DiscardActions(Seat), AiProfiles.Casual)
                .Select(scored => scored.Reasons.Single(reason => reason.Id == ReasonIds.RiskPercent).Value);

            Assert.IsTrue(risks.All(risk => risk > 0));
        }

        [Test]
        public void PointsTableStartingAtZeroStillGivesUsableScores()
        {
            var options = new HongKongOptions(minimumFaan: 0, limitFaan: 3, pointsByFaan: new[] { 0, 1, 2, 4 });
            var table = new TestTable().Hand(Seat, "123d 456b 78c 99c 34b N W");
            var ranked = Rank(table, table.DiscardActions(Seat), Careful, options: options);

            Assert.IsTrue(ranked.All(scored => !double.IsNaN(scored.Score)));
        }

        [Test]
        public void ChoosesADiscardWhenTheWallIsEmpty()
        {
            var table = new TestTable(0).Hand(Seat, "123d 456b 78c 99c 34b N W");
            var ranked = Rank(table, table.DiscardActions(Seat), Careful);

            Assert.IsTrue(ranked.All(scored => !double.IsNaN(scored.Score) && !double.IsInfinity(scored.Score)));
        }

        [Test]
        public void DiscardsExplainThePlan()
        {
            var table = new TestTable().Hand(Seat, "123d 456b 78c 99c 34b N W");
            var reasons = Rank(table, table.DiscardActions(Seat), Careful)[0].Reasons;

            Assert.IsTrue(reasons.Any(reason => reason.Id == ReasonIds.Plan && reason.Subject == HongKongPatterns.AllSequences));
            Assert.IsTrue(reasons.Any(reason => reason.Id == ReasonIds.HelpfulTiles && reason.Value > 0));
        }

        private static double DangerOf(TestTable table)
        {
            table.Hand(Seat, "123c 456c 789c 99c 5d 5b").Exposed(2, "111d 333d 777d");
            var ranked = Rank(table, table.DiscardActions(Seat), Careful);
            return ScoreOf(ranked, "5b") - ScoreOf(ranked, "5d");
        }

        private static AiProfile Profile(
            bool countsVisibleTiles = true,
            double claimEagerness = 1,
            double planLoyalty = 0,
            double defenceWeight = 1,
            double valueWeight = 1) =>
            new AiProfile(
                countsVisibleTiles: countsVisibleTiles,
                minimumAwareness: 1,
                slipChance: 0,
                slipTolerance: 0,
                claimEagerness: claimEagerness,
                planLoyalty: planLoyalty,
                valueWeight: valueWeight,
                defenceThreshold: 0,
                defenceWeight: defenceWeight,
                scoreCaution: 1);

        private static IReadOnlyList<ScoredAction> Rank(
            TestTable table, IReadOnlyList<PlayerAction> actions, AiProfile profile, HandMemory memory = null,
            HongKongOptions options = null) =>
            new HongKongStrategy(options ?? new HongKongOptions()).Rank(table.View(Seat), actions, profile, memory ?? new HandMemory(true));

        private static ScoredAction RankClaim(TestTable table, AiProfile profile, HandMemory memory = null) =>
            Rank(table, new PlayerAction[] { table.PungAction(Seat), new PassAction(Seat) }, profile, memory)[0];

        private static TileKind TopDiscard(TestTable table, AiProfile profile) =>
            ((DiscardAction)Rank(table, table.DiscardActions(Seat), profile)[0].Action).Tile.Kind;

        private static double ScoreOf(IEnumerable<ScoredAction> ranked, string tile) =>
            ranked.First(scored => IsDiscard(scored, tile)).Score;

        private static bool IsDiscard(ScoredAction scored, string tile) =>
            scored.Action is DiscardAction discard && discard.Tile.Kind == TileNotation.Kind(tile);
    }
}

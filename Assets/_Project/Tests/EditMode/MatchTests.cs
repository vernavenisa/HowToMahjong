using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class MatchTests
    {
        private static readonly HandOutcome Draw = new HandOutcome(new int[0], new int[4]);

        [Test]
        public void DealerStaysAfterWinning() => Assert.AreEqual(1, Next(Position(1), WonBy(1)).Value.DealerSeat);

        [Test]
        public void DealerStaysAfterADraw() => Assert.AreEqual(1, Next(Position(1), Draw).Value.DealerSeat);

        [Test]
        public void DealerMovesWhenConfiguredNotToStay()
        {
            var options = new HongKongOptions(dealerStaysOnWin: false, dealerStaysOnDraw: false);

            Assert.AreEqual(2, Next(Position(1), WonBy(1), options).Value.DealerSeat);
            Assert.AreEqual(2, Next(Position(1), Draw, options).Value.DealerSeat);
        }

        [Test]
        public void DealerMovesWhenAnotherSeatWins() => Assert.AreEqual(2, Next(Position(1), WonBy(3)).Value.DealerSeat);

        [Test]
        public void DealerStaysWhenSharingAWin() => Assert.AreEqual(1, Next(Position(1), WonBy(1, 3)).Value.DealerSeat);

        [Test]
        public void RoundWindChangesAfterFourDealers()
        {
            var winds = PlayDealers(new HongKongOptions(), 2).Select(position => position.RoundWind).ToArray();

            CollectionAssert.AreEqual(Enumerable.Repeat(Wind.East, 4), winds.Take(4));
            CollectionAssert.AreEqual(Enumerable.Repeat(Wind.South, 4), winds.Skip(4).Take(4));
        }

        [TestCase(1, 4)]
        [TestCase(4, 16)]
        public void MatchEndsAfterConfiguredRounds(int rounds, int expectedDealers) =>
            Assert.AreEqual(expectedDealers, PlayDealers(new HongKongOptions(rounds: rounds), 2).Count);

        [Test]
        public void CannotStartHandWhileOneIsRunning()
        {
            var match = new Match(HongKongRules.Create(new HongKongOptions()), 1);
            match.CreateNextHand();

            Assert.Throws<InvalidOperationException>(() => match.CreateNextHand());
        }

        [Test]
        public void CannotStartHandAfterMatchEnds()
        {
            var match = PlayMatch(1);

            Assert.IsTrue(match.IsFinished);
            Assert.Throws<InvalidOperationException>(() => match.CreateNextHand());
        }

        [Test]
        public void ScoresAddUpEveryHand()
        {
            var expected = new int[4];
            var match = PlayMatch(3, engine =>
            {
                for (var seat = 0; seat < expected.Length; seat++) expected[seat] += engine.Outcome.Payments[seat];
            });

            CollectionAssert.AreEqual(expected, match.Scores);
            Assert.IsTrue(expected.Any(score => score != 0));
        }

        [Test]
        public void MatchCarriesScoresIntoTheNextHand()
        {
            var match = new Match(HongKongRules.Create(new HongKongOptions(minimumFaan: 0)), 3);
            var random = new SeededRandom(3);
            HandEngine engine;
            do
            {
                engine = match.CreateNextHand();
                engine.Start();
                RandomPlayer.Play(engine, random);
            } while (match.Scores.All(score => score == 0));

            CollectionAssert.AreEqual(match.Scores, match.CreateNextHand().GetView(0).Players.Select(player => player.Score));
        }

        [Test]
        public void SameSeedReplaysTheSameMatch() => CollectionAssert.AreEqual(PlayMatch(5).Scores, PlayMatch(5).Scores);

        [Test]
        public void HandUsesTheMatchPosition()
        {
            var match = new Match(HongKongRules.Create(new HongKongOptions()), 1, 2);

            Assert.AreEqual(2, match.CreateNextHand().GetView(0).DealerSeat);
        }

        private static MatchPosition Position(int dealer) => new MatchPosition(dealer, Wind.East, 0);

        private static HandOutcome WonBy(params int[] winners) => new HandOutcome(winners, new int[4]);

        private static MatchPosition? Next(MatchPosition position, HandOutcome outcome, HongKongOptions options = null) =>
            new HongKongMatchRule(options ?? new HongKongOptions()).Next(position, outcome);

        private static List<MatchPosition> PlayDealers(HongKongOptions options, int firstDealer)
        {
            var rule = new HongKongMatchRule(options);
            var positions = new List<MatchPosition>();
            MatchPosition? position = rule.First(firstDealer);
            while (position.HasValue)
            {
                positions.Add(position.Value);
                position = rule.Next(position.Value, WonBy((position.Value.DealerSeat + 1) % 4));
            }

            return positions;
        }

        private static Match PlayMatch(ulong seed, Action<HandEngine> afterEachHand = null)
        {
            var match = new Match(HongKongRules.Create(new HongKongOptions(minimumFaan: 0, rounds: 1)), seed);
            var random = new SeededRandom(seed);
            while (!match.IsFinished)
            {
                var engine = match.CreateNextHand();
                engine.Start();
                RandomPlayer.Play(engine, random);
                afterEachHand?.Invoke(engine);
            }

            return match;
        }
    }
}

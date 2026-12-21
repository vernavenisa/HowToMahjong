using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    [Explicit("Plays hundreds of hands and takes several minutes. Run after changing AI weights.")]
    public class AiStrengthTests
    {
        private const int ComparisonHands = 400;
        private const int SeatCount = HongKongRules.SeatCount;
        private const double SlowestAverageDecision = 50;

        private static readonly HongKongOptions Options = new HongKongOptions();
        private static readonly AiProfile[] Profiles = { AiProfiles.Beginner, AiProfiles.Casual, AiProfiles.Experienced };

        [Test]
        public void ExperiencedOutscoresCasual() =>
            Assert.Greater(PlayTable(AiProfiles.Experienced, AiProfiles.Casual).Points, 0);

        [Test]
        public void CasualOutscoresBeginner() =>
            Assert.Greater(PlayTable(AiProfiles.Casual, AiProfiles.Beginner).Points, 0);

        [Test]
        public void BeginnerStillWinsAmongCasualPlayers() =>
            Assert.Greater(PlayTable(AiProfiles.Beginner, AiProfiles.Casual).Wins, 0);

        [Test]
        public void EveryDifficultyPlaysManyHands([Values(0, 1, 2)] int level) => PlayTable(Profiles[level], Profiles[level]);

        [Test]
        public void DecisionsAreQuick()
        {
            const int hands = 50;
            var players = CreatePlayers(AiProfiles.Experienced, AiProfiles.Experienced);
            var decisions = 0;
            var timer = Stopwatch.StartNew();
            for (var hand = 0; hand < hands; hand++) decisions += Play(hand, players, 0).Decisions;

            Assert.Less(timer.Elapsed.TotalMilliseconds / decisions, SlowestAverageDecision);
        }

        // Two of each player, moving seats every hand. Returns the first pair's results.
        private static (int Points, int Wins) PlayTable(AiProfile first, AiProfile second)
        {
            var players = CreatePlayers(first, second);
            var points = 0;
            var wins = 0;
            for (var hand = 0; hand < ComparisonHands; hand++)
            {
                var rotation = hand % SeatCount;
                var outcome = Play(hand / SeatCount, players, rotation).Outcome;
                for (var seat = 0; seat < SeatCount; seat++)
                {
                    if (!IsFirstPair((seat + rotation) % SeatCount)) continue;
                    points += outcome.Payments[seat];
                    wins += outcome.Winners.Contains(seat) ? 1 : 0;
                }
            }

            return (points, wins);
        }

        private static (HandOutcome Outcome, int Decisions) Play(int deal, IReadOnlyList<IPlayerAgent> players, int rotation)
        {
            var setup = new HandSetup(deal % SeatCount, Wind.East);
            var engine = new HandEngine(HongKongRules.Create(Options), setup, new SeededRandom((ulong)deal));
            var decisions = 0;
            var seated = Enumerable.Range(0, SeatCount)
                .Select(seat => (IPlayerAgent)new CountingPlayer(players[(seat + rotation) % SeatCount], () => decisions++))
                .ToArray();

            engine.Start();
            HandRunner.PlayToEnd(engine, seated);
            return (engine.Outcome, decisions);
        }

        private static bool IsFirstPair(int player) => player % 2 == 0;

        private static IReadOnlyList<IPlayerAgent> CreatePlayers(AiProfile first, AiProfile second) =>
            Enumerable.Range(0, SeatCount)
                .Select(player => new AiPlayer(
                    new HongKongStrategy(Options), IsFirstPair(player) ? first : second, new SeededRandom((ulong)player)))
                .ToArray();

        private sealed class CountingPlayer : IPlayerAgent
        {
            private readonly IPlayerAgent _player;
            private readonly Action _onDecision;

            public CountingPlayer(IPlayerAgent player, Action onDecision)
            {
                _player = player;
                _onDecision = onDecision;
            }

            public PlayerAction Decide(SeatView view, IReadOnlyList<PlayerAction> legalActions)
            {
                _onDecision();
                return _player.Decide(view, legalActions);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class Match
    {
        private readonly RuleSet _rules;
        private readonly SeededRandom _random;
        private readonly int[] _scores;

        private bool _isHandRunning;

        public MatchPosition Position { get; private set; }
        public bool IsFinished { get; private set; }
        public IReadOnlyList<int> Scores => _scores.ToArray();

        public Match(RuleSet rules, ulong seed, int firstDealer = 0)
        {
            if (rules.MatchRule == null) throw new ArgumentException("The rule set has no match rules", nameof(rules));
            if (firstDealer < 0 || firstDealer >= rules.SeatCount) throw new ArgumentOutOfRangeException(nameof(firstDealer));

            _rules = rules;
            _random = new SeededRandom(seed);
            _scores = new int[rules.SeatCount];
            Position = rules.MatchRule.First(firstDealer);
        }

        public HandEngine CreateNextHand()
        {
            if (IsFinished) throw new InvalidOperationException("The match has finished");
            if (_isHandRunning) throw new InvalidOperationException("The current hand has not finished");

            _isHandRunning = true;
            var engine = new HandEngine(_rules, new HandSetup(Position.DealerSeat, Position.RoundWind, Scores), _random);
            engine.Subscribe(Position.DealerSeat, gameEvent =>
            {
                if (gameEvent is HandEndedEvent ended) FinishHand(ended.Outcome);
            });
            return engine;
        }

        private void FinishHand(HandOutcome outcome)
        {
            _isHandRunning = false;
            for (var seat = 0; seat < _scores.Length; seat++) _scores[seat] += outcome.Payments[seat];

            var next = _rules.MatchRule.Next(Position, outcome);
            if (next.HasValue) Position = next.Value;
            else IsFinished = true;
        }
    }
}

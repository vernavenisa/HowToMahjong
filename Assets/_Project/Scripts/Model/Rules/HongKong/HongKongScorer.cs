using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    public sealed class HongKongScorer
    {
        private readonly int _limitFaan;

        public HongKongScorer(int limitFaan)
        {
            _limitFaan = limitFaan;
        }

        public ScoreResult Score(IReadOnlyList<HandReading> readings, HongKongWinContext context) =>
            readings.Select(reading => Score(reading, context))
                .OrderByDescending(score => score.Total)
                .ThenByDescending(score => score.UncappedTotal)
                .FirstOrDefault();

        private ScoreResult Score(HandReading reading, HongKongWinContext context)
        {
            var matched = HongKongPatterns.Definitions
                .Select(pattern => (Pattern: pattern, Count: pattern.CountMatches(reading, context)))
                .Where(match => match.Count > 0)
                .ToArray();

            var limit = matched.Select(match => match.Pattern).FirstOrDefault(pattern => pattern.IsLimit);
            if (limit != null) return LimitScore(reading, limit, matched.Select(match => match.Pattern));

            var awarded = new List<ScoredPattern>();
            var skipped = new List<SkippedPattern>();
            foreach (var (pattern, count) in matched)
            {
                var includedIn = matched.Select(match => match.Pattern).FirstOrDefault(other => other.Includes.Contains(pattern.Id));
                if (includedIn == null) awarded.Add(new ScoredPattern(pattern.Id, pattern.Faan * count));
                else skipped.Add(new SkippedPattern(pattern.Id, includedIn.Id));
            }

            var total = awarded.Sum(pattern => pattern.Value);
            return new ScoreResult(Math.Min(total, _limitFaan), total, awarded, skipped, reading);
        }

        private ScoreResult LimitScore(HandReading reading, PatternDefinition limit, IEnumerable<PatternDefinition> matched) =>
            new ScoreResult(
                _limitFaan,
                _limitFaan,
                new[] { new ScoredPattern(limit.Id, _limitFaan) },
                matched.Where(pattern => pattern != limit).Select(pattern => new SkippedPattern(pattern.Id, limit.Id)).ToArray(),
                reading,
                true);
    }
}

using System;
using System.Collections.Generic;

namespace Mahjong.Model.HongKong
{
    internal sealed class PatternDefinition
    {
        private readonly Func<HandReading, HongKongWinContext, int> _countMatches;

        public string Id { get; }
        public int Faan { get; }
        public bool IsLimit { get; }
        public IReadOnlyList<string> Includes { get; }

        private PatternDefinition(
            string id, int faan, bool isLimit, Func<HandReading, HongKongWinContext, int> countMatches, IReadOnlyList<string> includes)
        {
            Id = id;
            Faan = faan;
            IsLimit = isLimit;
            _countMatches = countMatches;
            Includes = includes;
        }

        public int CountMatches(HandReading reading, HongKongWinContext context) => _countMatches(reading, context);

        public static PatternDefinition Scoring(
            string id, int faan, Func<HandReading, HongKongWinContext, bool> matches, params string[] includes) =>
            new PatternDefinition(id, faan, false, (reading, context) => matches(reading, context) ? 1 : 0, includes);

        public static PatternDefinition PerMatch(string id, int faan, Func<HandReading, int> countMatches) =>
            new PatternDefinition(id, faan, false, (reading, _) => countMatches(reading), Array.Empty<string>());

        public static PatternDefinition Limit(string id, Func<HandReading, HongKongWinContext, bool> matches) =>
            new PatternDefinition(id, 0, true, (reading, context) => matches(reading, context) ? 1 : 0, Array.Empty<string>());
    }
}

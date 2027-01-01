using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;

namespace Mahjong.View
{
    // What the faan tray says about the player's hand.
    public sealed class FaanReport
    {
        private readonly HandProgress _progress;
        private readonly PatternGuide _guide;
        private readonly HongKongOptions _options;

        public int Faan => _progress.Faan;
        public int Minimum => _options.MinimumFaan;
        public bool IsComplete => _progress.IsComplete;
        public bool IsCompleteButShort => IsComplete && Faan < Minimum;
        public float Share => Math.Min(1, (float)Faan / Minimum);

        public FaanReport(HandProgress progress, PatternGuide guide, HongKongOptions options)
        {
            _progress = progress;
            _guide = guide;
            _options = options;
        }

        // Rare hands stay out of the way until they are close, unless asked for.
        public IReadOnlyList<FaanRow> RowsFor(PatternStatus status, bool showRare) =>
            _progress.Patterns
                .Where(pattern => pattern.Status == status)
                .Where(pattern => showRare || !_guide.IsRare(pattern.Id) || status == PatternStatus.Have || status == PatternStatus.Close)
                .OrderBy(pattern => status == PatternStatus.Close ? pattern.TilesNeeded : 0)
                .ThenBy(pattern => _guide.OrderOf(pattern.Id))
                .Select(pattern => new FaanRow(pattern.Id, _guide.NameOf(pattern.Id), WorthOf(pattern), FaanText.NoteOn(pattern)))
                .ToArray();

        // Faan earned since an earlier report, such as a second dragon pung.
        public IReadOnlyList<(string Name, int Faan)> EarnedSince(FaanReport earlier) =>
            _progress.Patterns
                .Where(pattern => pattern.Status == PatternStatus.Have)
                .Select(pattern => (_guide.NameOf(pattern.Id), pattern.Faan - earlier.HeldFaanOf(pattern.Id)))
                .Where(earned => earned.Item2 > 0)
                .ToArray();

        public GlossaryEntry Explain(string id)
        {
            var pattern = _progress.Patterns.Single(progress => progress.Id == id);
            var worth = HongKongPatterns.IsLimit(id) ? _options.LimitFaan : HongKongPatterns.FaanOf(id);
            var lines = new[] { $"{_guide.MeaningOf(id)}.", FaanText.WorthOf(worth), FaanText.InThisHand(pattern) };
            var example = pattern.Kind.HasValue ? TileNotation.Write(pattern.Kind.Value) : _guide.ExampleOf(id);
            return new GlossaryEntry(id, _guide.NameOf(id), string.Join("\n", lines.Where(line => line.Length > 0)), example);
        }

        private int HeldFaanOf(string id) =>
            _progress.Patterns.Where(pattern => pattern.Id == id && pattern.Status == PatternStatus.Have).Sum(pattern => pattern.Faan);

        private static string WorthOf(PatternProgress pattern)
        {
            switch (pattern.Status)
            {
                case PatternStatus.Have: return pattern.Faan > 0 ? pattern.Faan.ToString() : string.Empty;
                case PatternStatus.Impossible: return string.Empty;
                default: return $"+{pattern.Faan}";
            }
        }
    }
}

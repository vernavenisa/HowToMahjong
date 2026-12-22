using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // Everything the results card says about one win.
    public sealed class HandReport
    {
        public string Title { get; private set; }
        public WinningHand Hand { get; private set; } = WinningHand.Empty;
        public IReadOnlyList<string[]> Patterns { get; private set; } = Array.Empty<string[]>();
        public string Total { get; private set; } = string.Empty;
        public string Note { get; private set; } = string.Empty;
        public string Payment { get; private set; } = string.Empty;

        private HandReport()
        {
        }

        public static HandReport Draw() => new HandReport { Title = GameText.DrawTitle, Note = GameText.DrawDetail };

        public static HandReport For(
            HandWonEvent win, IReadOnlyList<Tile> bonus, IReadOnlyList<string> names, PatternGuide guide, int minimumFaan,
            int winNumber = 1, int winCount = 1)
        {
            var title = GameText.WinTitle(names[win.Seat]);
            var payment = PaymentFor(win, names);
            var isShared = winCount > 1;
            return new HandReport
            {
                Title = isShared ? GameText.OneOf(title, winNumber, winCount) : title,
                Hand = WinningHand.From(win, bonus),
                Patterns = win.Score.Awarded
                    .Select(pattern => new[] { guide.NameOf(pattern.Id), guide.MeaningOf(pattern.Id), pattern.Value.ToString() })
                    .ToArray(),
                Total = GameText.Total(win.Score.Total),
                Note = NoteOn(win.Score, guide, minimumFaan),
                Payment = isShared ? GameText.ForThisWin(payment) : payment
            };
        }

        private static string NoteOn(ScoreResult score, PatternGuide guide, int minimumFaan)
        {
            if (score.IsLimitHand) return GameText.LimitHand;

            var limit = score.UncappedTotal > score.Total
                ? GameText.OverLimit(score.UncappedTotal, score.Total)
                : GameText.MinimumToWin(minimumFaan);
            if (score.Skipped.Count == 0) return limit;

            var included = score.Skipped.Select(pattern => GameText.PartOf(guide.NameOf(pattern.Id), guide.NameOf(pattern.IncludedIn)));
            return limit + Environment.NewLine + GameText.AlreadyCounted(included);
        }

        private static string PaymentFor(HandWonEvent win, IReadOnlyList<string> names)
        {
            var payers = Enumerable.Range(0, win.Payments.Count).Where(seat => win.Payments[seat] < 0).ToArray();
            if (payers.Length == 0) return string.Empty;
            if (payers.Length == 1) return GameText.GaveUpWinningTile(names[payers[0]], -win.Payments[payers[0]]);

            var isEven = payers.Select(seat => win.Payments[seat]).Distinct().Count() == 1;
            return isEven && win.Hand.Contains(win.WinningTile)
                ? GameText.EveryonePays(names[win.Seat], -win.Payments[payers[0]])
                : GameText.EachPays(payers.Select(seat => (names[seat], -win.Payments[seat])));
        }
    }
}

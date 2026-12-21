using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    public sealed class HongKongOptions
    {
        public const int DefaultMinimumFaan = 3;
        public const int DefaultLimitFaan = 10;
        public const int DefaultRounds = 4;
        public const int MaximumRounds = 4;

        public static IReadOnlyList<int> DefaultPointsByFaan { get; } =
            Array.AsReadOnly(new[] { 1, 2, 4, 8, 16, 24, 32, 48, 64, 96, 128 });

        public int MinimumFaan { get; }
        public int LimitFaan { get; }
        public bool UseBonusTiles { get; }
        public DiscardPayment DiscardPayment { get; }
        public MultipleWinners MultipleWinners { get; }
        public bool DealerStaysOnWin { get; }
        public bool DealerStaysOnDraw { get; }
        public int Rounds { get; }
        public bool AllowSevenPairs { get; }
        public IReadOnlyList<int> PointsByFaan { get; }

        public HongKongOptions(
            int minimumFaan = DefaultMinimumFaan,
            int limitFaan = DefaultLimitFaan,
            bool useBonusTiles = true,
            DiscardPayment discardPayment = DiscardPayment.DiscarderPaysAll,
            MultipleWinners multipleWinners = MultipleWinners.AllPaid,
            bool dealerStaysOnWin = true,
            bool dealerStaysOnDraw = true,
            int rounds = DefaultRounds,
            bool allowSevenPairs = false,
            IReadOnlyList<int> pointsByFaan = null)
        {
            MinimumFaan = minimumFaan;
            LimitFaan = limitFaan;
            UseBonusTiles = useBonusTiles;
            DiscardPayment = discardPayment;
            MultipleWinners = multipleWinners;
            DealerStaysOnWin = dealerStaysOnWin;
            DealerStaysOnDraw = dealerStaysOnDraw;
            Rounds = rounds;
            AllowSevenPairs = allowSevenPairs;
            PointsByFaan = Array.AsReadOnly((pointsByFaan ?? DefaultPointsByFaan).ToArray());

            if (minimumFaan < 0 || minimumFaan > limitFaan)
            {
                throw new ArgumentException("The minimum faan must be between zero and the limit", nameof(minimumFaan));
            }

            if (limitFaan >= PointsByFaan.Count) throw new ArgumentException("The points table must reach the limit", nameof(limitFaan));
            if (rounds < 1 || rounds > MaximumRounds) throw new ArgumentException("A match has one to four rounds", nameof(rounds));
        }
    }
}

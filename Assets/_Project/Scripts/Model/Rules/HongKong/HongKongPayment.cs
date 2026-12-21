using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    public static class HongKongPayment
    {
        private const int HalfShare = 2;
        private const int QuarterShare = 4;

        public static IReadOnlyList<int> Calculate(
            HongKongOptions options, int faan, int winner, IReadOnlyList<int> allWinners, int? discarder, int seatCount)
        {
            var points = options.PointsByFaan[faan];
            var payments = new int[seatCount];

            for (var seat = 0; seat < seatCount; seat++)
            {
                if (allWinners.Contains(seat)) continue;

                var owed = AmountOwed(options.DiscardPayment, points, seat, discarder);
                payments[seat] -= owed;
                payments[winner] += owed;
            }

            return payments;
        }

        private static int AmountOwed(DiscardPayment discardPayment, int points, int seat, int? discarder)
        {
            if (discarder == null) return DivideRoundingUp(points, HalfShare);
            if (discardPayment == DiscardPayment.DiscarderPaysAll) return seat == discarder ? points : 0;
            return DivideRoundingUp(points, seat == discarder ? HalfShare : QuarterShare);
        }

        private static int DivideRoundingUp(int amount, int divisor) => (amount + divisor - 1) / divisor;
    }
}

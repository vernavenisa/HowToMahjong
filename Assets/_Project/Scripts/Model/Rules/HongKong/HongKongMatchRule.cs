using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class HongKongMatchRule : IMatchRule
    {
        private readonly HongKongOptions _options;

        public HongKongMatchRule(HongKongOptions options)
        {
            _options = options;
        }

        public MatchPosition First(int firstDealer) => new MatchPosition(firstDealer, Wind.East, 0);

        public MatchPosition? Next(MatchPosition current, HandOutcome outcome)
        {
            if (DealerStays(current, outcome)) return current;

            var nextDealer = (current.DealerSeat + 1) % HongKongRules.SeatCount;
            var dealersFinished = current.DealersFinished + 1;
            if (dealersFinished < HongKongRules.SeatCount) return new MatchPosition(nextDealer, current.RoundWind, dealersFinished);
            if ((int)current.RoundWind >= _options.Rounds) return null;
            return new MatchPosition(nextDealer, current.RoundWind + 1, 0);
        }

        private bool DealerStays(MatchPosition current, HandOutcome outcome) =>
            outcome.IsDraw
                ? _options.DealerStaysOnDraw
                : _options.DealerStaysOnWin && outcome.Winners.Contains(current.DealerSeat);
    }
}

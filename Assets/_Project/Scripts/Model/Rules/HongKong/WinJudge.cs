using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class WinJudge
    {
        private readonly HongKongOptions _options;
        private readonly IHandEvaluator _evaluator;
        private readonly HongKongScorer _scorer;

        public WinJudge(HongKongOptions options)
        {
            _options = options;
            _evaluator = new HongKongHandEvaluator(options.AllowSevenPairs);
            _scorer = new HongKongScorer(options.LimitFaan);
        }

        public ScoreResult JudgeSelfDraw(HandState state, int seat)
        {
            var drawn = state.Seats[seat].Drawn;
            if (drawn == null) return null;

            var isFirstDraw = seat == state.DealerSeat && state.DiscardCount == 0 && HasNoMelds(state);
            var context = new HongKongWinContext(
                SeatWind(state, seat), state.RoundWind, drawn.Value.Kind, BonusKinds(state, seat), _options.UseBonusTiles,
                isSelfDraw: true,
                isLastTile: state.Wall.Remaining == 0,
                kongStreak: state.RuleState<HongKongRuleState>().KongStreak(state),
                isHeavenly: isFirstDraw);

            return Judge(state, seat, HandKinds(state, seat), context);
        }

        public ScoreResult JudgeClaim(HandState state, int seat, ClaimOffer offer)
        {
            var isFirstDiscard = offer.FromSeat == state.DealerSeat && state.DiscardCount == 1 && HasNoMelds(state);
            var context = new HongKongWinContext(
                SeatWind(state, seat), state.RoundWind, offer.Tile.Kind, BonusKinds(state, seat), _options.UseBonusTiles,
                isLastTile: state.Wall.Remaining == 0,
                isRobbingKong: offer.IsAddedKong,
                isEarthly: isFirstDiscard);

            return Judge(state, seat, HandKinds(state, seat).Append(offer.Tile.Kind), context);
        }

        public void PayWinner(
            HandState state, int seat, IReadOnlyList<int> allWinners, Tile winningTile, ScoreResult score, int? discarder)
        {
            var payments = HongKongPayment.Calculate(_options, score.Total, seat, allWinners, discarder, state.Seats.Count);
            state.RecordWin(seat, winningTile, score, payments);
        }

        private ScoreResult Judge(HandState state, int seat, IEnumerable<TileKind> concealed, HongKongWinContext context)
        {
            var score = _scorer.Score(_evaluator.GetReadings(concealed.ToArray(), state.Seats[seat].Melds), context);
            return score != null && score.Total >= _options.MinimumFaan ? score : null;
        }

        private static bool HasNoMelds(HandState state) => state.Seats.All(seat => seat.Melds.Count == 0);

        private static IEnumerable<TileKind> HandKinds(HandState state, int seat) =>
            state.Seats[seat].Concealed.Select(tile => tile.Kind);

        private static IReadOnlyList<TileKind> BonusKinds(HandState state, int seat) =>
            state.Seats[seat].Bonus.Select(tile => tile.Kind).ToArray();

        private static Wind SeatWind(HandState state, int seat) =>
            Wind.East + (seat - state.DealerSeat + state.Seats.Count) % state.Seats.Count;
    }
}

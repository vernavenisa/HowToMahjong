using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class WinClaim : IClaimRule
    {
        private readonly WinJudge _judge;

        public int Priority => (int)ClaimPriority.Win;
        public bool AllowsSeveral { get; }

        public WinClaim(WinJudge judge, bool allowsSeveral)
        {
            _judge = judge;
            AllowsSeveral = allowsSeveral;
        }

        public IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer)
        {
            if (_judge.JudgeClaim(state, seat, offer) != null) yield return new DeclareWinAction(seat);
        }

        public bool Handles(PlayerAction action) => action is DeclareWinAction;

        public IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow)
        {
            var winners = claims.Select(claim => claim.Seat).ToArray();
            foreach (var seat in winners)
            {
                _judge.PayWinner(state, seat, winners, offer.Tile, _judge.JudgeClaim(state, seat, offer), offer.FromSeat);
            }

            return flow.EndAfterWin(state, winners.Last());
        }
    }
}

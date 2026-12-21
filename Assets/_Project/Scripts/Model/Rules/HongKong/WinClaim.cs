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
            foreach (var claim in claims)
            {
                _judge.PayWinner(state, claim.Seat, offer.Tile, _judge.JudgeClaim(state, claim.Seat, offer), offer.FromSeat);
            }

            return flow.EndAfterWin(state, claims.Last().Seat);
        }
    }
}

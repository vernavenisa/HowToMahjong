using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class ChowClaim : IClaimRule
    {
        public int Priority => (int)ClaimPriority.Sequence;
        public bool AllowsSeveral => false;

        public IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer)
        {
            var isNextSeat = seat == state.NextActiveSeat(offer.FromSeat);
            if (offer.IsAddedKong || state.Wall.Remaining == 0 || !isNextSeat || !offer.Tile.Kind.IsSuited) yield break;

            var hand = state.Seats[seat].Concealed.OrderBy(tile => tile.Id).ToArray();
            var offered = offer.Tile.Kind;

            for (var lowest = offered.Rank - HongKongHandEvaluator.SetSize + 1; lowest <= offered.Rank; lowest++)
            {
                var needed = Enumerable.Range(lowest, HongKongHandEvaluator.SetSize)
                    .Where(rank => rank != offered.Rank)
                    .Select(rank => new TileKind(offered.Category, rank))
                    .ToArray();
                if (needed.All(kind => hand.Any(tile => tile.Kind == kind)))
                {
                    var fromHand = needed.Select(kind => hand.First(tile => tile.Kind == kind)).ToArray();
                    yield return new ClaimMeldAction(seat, MeldType.Sequence, fromHand);
                }
            }
        }

        public bool Handles(PlayerAction action) => action is ClaimMeldAction claim && claim.Type == MeldType.Sequence;

        public IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow)
        {
            var claim = (ClaimMeldAction)claims[0];
            var lowestRank = claim.FromHand.Append(offer.Tile).Min(tile => tile.Kind.Rank);
            state.AddClaimedMeld(claim, new TileKind(offer.Tile.Kind.Category, lowestRank), offer);
            return flow.Decide(claim.Seat);
        }
    }
}

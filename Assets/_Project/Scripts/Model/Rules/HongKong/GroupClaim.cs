using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class GroupClaim : IClaimRule
    {
        private const int FromHandForPung = HongKongHandEvaluator.SetSize - 1;
        private const int FromHandForKong = HongKongHandEvaluator.KongSize - 1;

        public int Priority => (int)ClaimPriority.Group;
        public bool AllowsSeveral => false;

        public IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer)
        {
            if (offer.IsAddedKong || state.Wall.Remaining == 0) yield break;

            var matching = state.Seats[seat].Concealed
                .Where(tile => tile.Kind == offer.Tile.Kind)
                .OrderBy(tile => tile.Id)
                .ToArray();

            if (matching.Length >= FromHandForPung)
            {
                yield return new ClaimMeldAction(seat, MeldType.Group, matching.Take(FromHandForPung).ToArray());
            }

            if (matching.Length >= FromHandForKong) yield return new ClaimMeldAction(seat, MeldType.Group, matching);
        }

        public bool Handles(PlayerAction action) => action is ClaimMeldAction claim && claim.Type == MeldType.Group;

        public IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow)
        {
            var claim = (ClaimMeldAction)claims[0];
            state.AddClaimedMeld(claim, offer.Tile.Kind, offer);
            if (claim.FromHand.Count == FromHandForPung) return flow.Decide(claim.Seat);

            state.RuleState<HongKongRuleState>().RecordKong(state);
            return flow.Draw(claim.Seat, DrawSource.Back);
        }
    }
}

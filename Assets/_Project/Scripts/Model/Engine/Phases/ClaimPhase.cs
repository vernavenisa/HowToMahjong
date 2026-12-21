using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    internal sealed class ClaimPhase : IPhase
    {
        private readonly ClaimOffer _offer;
        private readonly IReadOnlyList<IClaimRule> _rules;
        private readonly IPhase _ifUnclaimed;
        private readonly TurnFlow _flow;

        public ClaimPhase(ClaimOffer offer, IReadOnlyList<IClaimRule> rules, IPhase ifUnclaimed, TurnFlow flow)
        {
            _offer = offer;
            _rules = rules;
            _ifUnclaimed = ifUnclaimed;
            _flow = flow;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat)
        {
            if (seat == _offer.FromSeat || !state.Seats[seat].IsActive) return Array.Empty<PlayerAction>();

            var claims = _rules.SelectMany(rule => rule.GetClaims(state, seat, _offer)).ToList();
            if (claims.Count > 0) claims.Add(new PassAction(seat));
            return claims;
        }

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            state.Offered = null;

            var claims = actions
                .Where(action => !(action is PassAction))
                .Select(action => (Action: action, Rule: _rules.First(rule => rule.Handles(action))))
                .OrderBy(claim => claim.Rule.Priority)
                .ThenBy(claim => TurnsAway(claim.Action.Seat, state.Seats.Count))
                .ToArray();
            if (claims.Length == 0) return _ifUnclaimed;

            var winner = claims[0];
            var accepted = winner.Rule.AllowsSeveral
                ? claims.Where(claim => claim.Rule == winner.Rule).Select(claim => claim.Action).ToArray()
                : new[] { winner.Action };
            return winner.Rule.Apply(state, accepted, _offer, _flow);
        }

        private int TurnsAway(int seat, int seatCount) => (seat - _offer.FromSeat + seatCount) % seatCount;
    }
}

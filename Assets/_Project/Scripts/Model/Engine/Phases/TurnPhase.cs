using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    internal sealed class TurnPhase : IPhase
    {
        private readonly int _seat;
        private readonly IReadOnlyList<ITurnActionRule> _rules;
        private readonly IDiscardRule _discardRule;
        private readonly TurnFlow _flow;

        public TurnPhase(int seat, IReadOnlyList<ITurnActionRule> rules, IDiscardRule discardRule, TurnFlow flow)
        {
            _seat = seat;
            _rules = rules;
            _discardRule = discardRule;
            _flow = flow;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat)
        {
            if (seat != _seat) return Array.Empty<PlayerAction>();

            var discards = state.Seats[seat].Concealed
                .Where(tile => _discardRule == null || _discardRule.Allows(state, seat, tile))
                .Select(tile => new DiscardAction(seat, tile));
            return _rules.SelectMany(rule => rule.GetActions(state, seat)).Concat(discards).ToArray();
        }

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            var action = actions[0];
            if (!(action is DiscardAction discard)) return _rules.First(rule => rule.Handles(action)).Apply(state, action, _flow);

            state.Discard(_seat, discard.Tile);
            var nextDraw = _flow.Draw(state.NextActiveSeat(_seat), DrawSource.Front);
            return _flow.OfferClaims(state, new ClaimOffer(discard.Tile, _seat, false), nextDraw);
        }
    }
}

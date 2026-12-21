using System;
using System.Collections.Generic;

namespace Mahjong.Model
{
    internal sealed class TurnFlow
    {
        private readonly IReadOnlyList<ITurnActionRule> _turnRules;
        private readonly IReadOnlyList<IClaimRule> _claimRules;
        private readonly IHandEndRule _endRule;
        private readonly Predicate<TileKind> _isBonus;
        private readonly IDiscardRule _discardRule;

        public TurnFlow(
            IReadOnlyList<ITurnActionRule> turnRules,
            IReadOnlyList<IClaimRule> claimRules,
            IHandEndRule endRule,
            Predicate<TileKind> isBonus,
            IDiscardRule discardRule = null)
        {
            _turnRules = turnRules;
            _claimRules = claimRules;
            _endRule = endRule;
            _isBonus = isBonus;
            _discardRule = discardRule;
        }

        public IPhase Draw(int seat, DrawSource source) => new DrawPhase(seat, source, this, _endRule, _isBonus);

        public IPhase Decide(int seat) => new TurnPhase(seat, _turnRules, _discardRule, this);

        public IPhase OfferClaims(HandState state, ClaimOffer offer, IPhase ifUnclaimed)
        {
            state.Offered = offer.Tile;
            return new ClaimPhase(offer, _claimRules, ifUnclaimed, this);
        }

        public IPhase EndAfterWin(HandState state, int lastSeat) => _endRule.AfterWin(state, lastSeat, this);
    }
}

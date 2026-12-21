using System;
using System.Collections.Generic;

namespace Mahjong.Model
{
    internal sealed class DrawPhase : IPhase
    {
        private readonly int _seat;
        private readonly DrawSource _source;
        private readonly TurnFlow _flow;
        private readonly IHandEndRule _endRule;
        private readonly Predicate<TileKind> _isBonus;

        public DrawPhase(int seat, DrawSource source, TurnFlow flow, IHandEndRule endRule, Predicate<TileKind> isBonus)
        {
            _seat = seat;
            _source = source;
            _flow = flow;
            _endRule = endRule;
            _isBonus = isBonus;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) => Array.Empty<PlayerAction>();

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            if (!state.TryDraw(_seat, _source, out var tile)) return _endRule.AfterExhaustion(state);

            while (_isBonus(tile.Kind))
            {
                state.RevealBonus(_seat, tile);
                if (!state.TryDraw(_seat, DrawSource.Back, out tile)) return _endRule.AfterExhaustion(state);
            }

            state.Seats[_seat].Drawn = tile;
            return _flow.Decide(_seat);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Mahjong.Model
{
    internal sealed class DealPhase : IPhase
    {
        private readonly int _handSize;
        private readonly Func<HandState, IPhase> _next;

        public DealPhase(int handSize, Func<HandState, IPhase> next)
        {
            _handSize = handSize;
            _next = next;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) => Array.Empty<PlayerAction>();

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            for (var offset = 0; offset < state.Seats.Count; offset++)
            {
                Deal(state, (state.DealerSeat + offset) % state.Seats.Count);
            }

            return _next(state);
        }

        private void Deal(HandState state, int seat)
        {
            var hand = state.Seats[seat].Concealed;
            while (hand.Count < _handSize)
            {
                if (!state.Wall.TryDrawFront(out var tile)) throw new InvalidOperationException("The wall is too small to deal");
                hand.Add(tile);
            }

            state.Raise(new TilesDealtEvent(seat, hand));
        }
    }
}

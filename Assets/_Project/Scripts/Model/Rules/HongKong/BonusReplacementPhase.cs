using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class BonusReplacementPhase : IPhase
    {
        private readonly Predicate<TileKind> _isBonus;
        private readonly TurnFlow _flow;

        public BonusReplacementPhase(Predicate<TileKind> isBonus, TurnFlow flow)
        {
            _isBonus = isBonus;
            _flow = flow;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) => Array.Empty<PlayerAction>();

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            for (var offset = 0; offset < state.Seats.Count; offset++)
            {
                ReplaceBonusTiles(state, (state.DealerSeat + offset) % state.Seats.Count);
            }

            return _flow.Draw(state.DealerSeat, DrawSource.Front);
        }

        private void ReplaceBonusTiles(HandState state, int seat)
        {
            var bonusTiles = FindBonusTiles(state, seat);
            while (bonusTiles.Count > 0)
            {
                foreach (var tile in bonusTiles) state.RevealBonus(seat, tile);
                foreach (var _ in bonusTiles) state.TryDraw(seat, DrawSource.Back, out var _);
                bonusTiles = FindBonusTiles(state, seat);
            }
        }

        private IReadOnlyList<Tile> FindBonusTiles(HandState state, int seat) =>
            state.Seats[seat].Concealed.Where(tile => _isBonus(tile.Kind)).ToArray();
    }
}

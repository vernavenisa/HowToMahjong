using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class CompleteAddedKongPhase : IPhase
    {
        private readonly int _seat;
        private readonly Meld _pung;
        private readonly Tile _tile;
        private readonly TurnFlow _flow;

        public CompleteAddedKongPhase(int seat, Meld pung, Tile tile, TurnFlow flow)
        {
            _seat = seat;
            _pung = pung;
            _tile = tile;
            _flow = flow;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) => Array.Empty<PlayerAction>();

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
        {
            var kong = new Meld(_pung.Type, _tile.Kind, _pung.Tiles.Append(_tile).ToArray(), _pung.IsExposed, _pung.ClaimedFrom);
            state.Seats[_seat].Concealed.Remove(_tile);
            state.UpgradeMeld(_seat, _pung, kong);
            state.RuleState<HongKongRuleState>().RecordKong(state);
            return _flow.Draw(_seat, DrawSource.Back);
        }
    }
}

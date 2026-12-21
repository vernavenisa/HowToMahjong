using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    internal sealed class KongTurnAction : ITurnActionRule
    {
        public IEnumerable<PlayerAction> GetActions(HandState state, int seat)
        {
            var player = state.Seats[seat];
            if (player.Drawn == null || state.Wall.Remaining == 0) return Enumerable.Empty<PlayerAction>();

            return player.Concealed
                .GroupBy(tile => tile.Kind)
                .Where(group => group.Count() == HongKongHandEvaluator.KongSize || FindPung(player, group.Key) != null)
                .Select(group => new DeclareKongAction(seat, group.Key));
        }

        public bool Handles(PlayerAction action) => action is DeclareKongAction;

        public IPhase Apply(HandState state, PlayerAction action, TurnFlow flow)
        {
            var kind = ((DeclareKongAction)action).Kind;
            var player = state.Seats[action.Seat];
            var tiles = player.Concealed.Where(tile => tile.Kind == kind).ToArray();
            player.Drawn = null;

            var pung = FindPung(player, kind);
            if (pung != null)
            {
                state.Raise(new KongDeclaredEvent(action.Seat, tiles[0]));
                var complete = new CompleteAddedKongPhase(action.Seat, pung, tiles[0], flow);
                return flow.OfferClaims(state, new ClaimOffer(tiles[0], action.Seat, true), complete);
            }

            foreach (var tile in tiles) player.Concealed.Remove(tile);
            state.AddMeld(action.Seat, new Meld(MeldType.Group, kind, tiles, false, null));
            state.RuleState<HongKongRuleState>().RecordKong(state);
            return flow.Draw(action.Seat, DrawSource.Back);
        }

        private static Meld FindPung(SeatState player, TileKind kind) =>
            player.Melds.FirstOrDefault(meld =>
                meld.Type == MeldType.Group && meld.Kind == kind && meld.Tiles.Count == HongKongHandEvaluator.SetSize);
    }
}

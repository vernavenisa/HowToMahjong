using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class SeatView
    {
        private readonly object[] _ruleViews;

        public int Seat { get; }
        public IReadOnlyList<Tile> Hand { get; }
        public Tile? Drawn { get; }
        public Tile? Offered { get; }
        public int? OfferedBy { get; }
        public IReadOnlyList<PlayerView> Players { get; }
        public int WallRemaining { get; }
        public int DealerSeat { get; }
        public Wind RoundWind { get; }

        internal SeatView(HandState state, int seat)
        {
            Seat = seat;
            Hand = state.Seats[seat].Concealed.ToArray();
            Drawn = state.Seats[seat].Drawn;
            Offered = state.Offer?.Tile;
            OfferedBy = state.Offer?.FromSeat;
            Players = state.Seats.Select((_, player) => new PlayerView(state, player, player == seat)).ToArray();
            WallRemaining = state.Wall.Remaining;
            DealerSeat = state.DealerSeat;
            RoundWind = state.RoundWind;
            _ruleViews = state.RuleStates.Select(ruleState => ruleState.ViewFor(seat)).ToArray();
        }

        public T RuleView<T>() where T : class => _ruleViews.OfType<T>().FirstOrDefault();
    }
}

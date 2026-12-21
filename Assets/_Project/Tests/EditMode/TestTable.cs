using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.Tests
{
    internal sealed class TestTable
    {
        private const int SeatCount = 4;

        private readonly HandState _state;
        private int _nextId;

        public TestTable(int wallRemaining = 60, Wind roundWind = Wind.East, int[] scores = null)
        {
            var wall = new Wall(TileSets.HongKong(true).CreateTiles().Take(wallRemaining).ToArray());
            _state = new HandState(SeatCount, wall, new HandSetup(0, roundWind, scores), _ => { });
        }

        public TestTable Hand(int seat, string tiles)
        {
            _state.Seats[seat].Concealed.AddRange(Create(tiles));
            return this;
        }

        public TestTable Exposed(int seat, string melds)
        {
            _state.Seats[seat].Melds.AddRange(TestMelds.Exposed(melds));
            return this;
        }

        public TestTable Discards(int seat, string tiles)
        {
            _state.Seats[seat].Discards.AddRange(Create(tiles));
            return this;
        }

        public TestTable Bonus(int seat, string tiles)
        {
            _state.Seats[seat].Bonus.AddRange(Create(tiles));
            return this;
        }

        public TestTable Offer(int fromSeat, string tile)
        {
            Discards(fromSeat, tile);
            _state.Offer = new ClaimOffer(_state.Seats[fromSeat].Discards.Last(), fromSeat, false);
            return this;
        }

        public SeatView View(int seat) => new SeatView(_state, seat);

        public IReadOnlyList<PlayerAction> DiscardActions(int seat) =>
            _state.Seats[seat].Concealed.Select(tile => new DiscardAction(seat, tile)).ToArray();

        public ClaimMeldAction PungAction(int seat) =>
            new ClaimMeldAction(seat, MeldType.Group,
                _state.Seats[seat].Concealed.Where(tile => tile.Kind == _state.Offer.Tile.Kind).Take(2).ToArray());

        private IEnumerable<Tile> Create(string tiles) =>
            TileNotation.Kinds(tiles).Select(kind => new Tile(_nextId++, kind)).ToArray();
    }
}

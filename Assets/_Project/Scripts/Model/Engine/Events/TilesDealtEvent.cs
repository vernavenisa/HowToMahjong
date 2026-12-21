using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class TilesDealtEvent : GameEvent
    {
        public int Seat { get; }
        public int Count { get; }
        public IReadOnlyList<Tile> Tiles { get; }

        public TilesDealtEvent(int seat, IReadOnlyList<Tile> tiles) : this(seat, tiles.Count, tiles.ToArray()) { }

        private TilesDealtEvent(int seat, int count, IReadOnlyList<Tile> tiles)
        {
            Seat = seat;
            Count = count;
            Tiles = tiles;
        }

        public override GameEvent ViewedBy(int seat) =>
            seat == Seat ? this : new TilesDealtEvent(Seat, Count, Array.Empty<Tile>());
    }
}

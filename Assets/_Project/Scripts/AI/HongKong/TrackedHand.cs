using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    // What one player can see of their own hand and the table.
    public sealed class TrackedHand
    {
        public IReadOnlyList<TileKind> Concealed { get; set; }
        public TileKind? Drawn { get; set; }
        public IReadOnlyList<Meld> Melds { get; set; }
        public IReadOnlyList<TileKind> Bonus { get; set; }
        public IReadOnlyList<TileKind> OthersBonus { get; set; }

        // Tiles out of reach: discards that were passed over, and sets on the table. The latest discard can still be called.
        public IReadOnlyList<TileKind> Gone { get; set; }
        public Wind SeatWind { get; set; }
        public Wind RoundWind { get; set; }
        public bool IsDealer { get; set; }
        public bool IsOpening { get; set; }
    }
}

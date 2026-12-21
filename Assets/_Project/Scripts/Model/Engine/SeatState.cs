using System.Collections.Generic;

namespace Mahjong.Model
{
    internal sealed class SeatState
    {
        public List<Tile> Concealed { get; } = new List<Tile>();
        public List<Meld> Melds { get; } = new List<Meld>();
        public List<Tile> Bonus { get; } = new List<Tile>();
        public List<Tile> Discards { get; } = new List<Tile>();
        public Tile? Drawn { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

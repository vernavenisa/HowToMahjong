using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.Tests
{
    internal static class TileAudit
    {
        public static List<int> AllIds(HandState state) =>
            state.Wall.Tiles
                .Concat(state.Seats.SelectMany(seat => seat.Concealed
                    .Concat(seat.Melds.SelectMany(meld => meld.Tiles))
                    .Concat(seat.Bonus)
                    .Concat(seat.Discards)))
                .Select(tile => tile.Id)
                .ToList();
    }
}

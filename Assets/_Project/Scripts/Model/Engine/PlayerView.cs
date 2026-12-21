using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class PlayerView
    {
        public int Score { get; }
        public Wind SeatWind { get; }
        public int ConcealedCount { get; }
        public IReadOnlyList<Meld> Melds { get; }
        public IReadOnlyList<Tile> Bonus { get; }
        public IReadOnlyList<Tile> Discards { get; }
        public bool IsActive { get; }

        internal PlayerView(HandState state, int index, bool isOwner)
        {
            var seat = state.Seats[index];
            Score = state.Scores[index];
            SeatWind = state.SeatWind(index);
            ConcealedCount = seat.Concealed.Count;
            Melds = seat.Melds.Select(meld => meld.ViewedBy(isOwner)).ToArray();
            Bonus = seat.Bonus.ToArray();
            Discards = seat.Discards.ToArray();
            IsActive = seat.IsActive;
        }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class HandWonEvent : GameEvent
    {
        public int Seat { get; }
        public Tile WinningTile { get; }
        public IReadOnlyList<Tile> Hand { get; }
        public IReadOnlyList<Meld> Melds { get; }
        public ScoreResult Score { get; }
        public IReadOnlyList<int> Payments { get; }

        public HandWonEvent(
            int seat,
            Tile winningTile,
            IReadOnlyList<Tile> hand,
            IReadOnlyList<Meld> melds,
            ScoreResult score,
            IReadOnlyList<int> payments)
        {
            Seat = seat;
            WinningTile = winningTile;
            Hand = hand.ToArray();
            Melds = melds.ToArray();
            Score = score;
            Payments = payments.ToArray();
        }
    }
}

namespace Mahjong.Model
{
    internal sealed class ClaimOffer
    {
        public Tile Tile { get; }
        public int FromSeat { get; }
        public bool IsAddedKong { get; }

        public ClaimOffer(Tile tile, int fromSeat, bool isAddedKong)
        {
            Tile = tile;
            FromSeat = fromSeat;
            IsAddedKong = isAddedKong;
        }
    }
}

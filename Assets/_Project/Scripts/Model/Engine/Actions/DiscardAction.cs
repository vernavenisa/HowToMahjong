namespace Mahjong.Model
{
    public sealed class DiscardAction : PlayerAction
    {
        public Tile Tile { get; }

        public DiscardAction(int seat, Tile tile) : base(seat)
        {
            Tile = tile;
        }

        protected override bool HasSameDetails(PlayerAction other) => ((DiscardAction)other).Tile == Tile;
    }
}

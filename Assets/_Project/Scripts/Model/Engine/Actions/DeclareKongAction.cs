namespace Mahjong.Model
{
    public sealed class DeclareKongAction : PlayerAction
    {
        public TileKind Kind { get; }

        public DeclareKongAction(int seat, TileKind kind) : base(seat)
        {
            Kind = kind;
        }

        protected override bool HasSameDetails(PlayerAction other) => ((DeclareKongAction)other).Kind == Kind;
    }
}

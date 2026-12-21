using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class ClaimMeldAction : PlayerAction
    {
        public MeldType Type { get; }
        public IReadOnlyList<Tile> FromHand { get; }

        public ClaimMeldAction(int seat, MeldType type, IReadOnlyList<Tile> fromHand) : base(seat)
        {
            Type = type;
            FromHand = fromHand.ToArray();
        }

        protected override bool HasSameDetails(PlayerAction other)
        {
            var claim = (ClaimMeldAction)other;
            return claim.Type == Type && claim.FromHand.SequenceEqual(FromHand);
        }
    }
}

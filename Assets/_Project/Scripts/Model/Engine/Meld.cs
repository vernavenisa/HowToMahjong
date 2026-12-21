using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class Meld
    {
        public MeldType Type { get; }
        public TileKind? Kind { get; }
        public IReadOnlyList<Tile> Tiles { get; }
        public int Size { get; }
        public bool IsExposed { get; }
        public bool IsFaceDown { get; }
        public int? ClaimedFrom { get; }

        public Meld(
            MeldType type, TileKind kind, IReadOnlyList<Tile> tiles, bool isExposed, int? claimedFrom, bool isFaceDown = false)
        {
            Type = type;
            Kind = kind;
            Tiles = tiles.ToArray();
            Size = tiles.Count;
            IsExposed = isExposed;
            ClaimedFrom = claimedFrom;
            IsFaceDown = isFaceDown;
        }

        private Meld(MeldType type, int size)
        {
            Type = type;
            Tiles = Array.Empty<Tile>();
            Size = size;
            IsFaceDown = true;
        }

        internal Meld ViewedBy(bool isOwner) => isOwner || !IsFaceDown ? this : new Meld(Type, Size);
    }
}

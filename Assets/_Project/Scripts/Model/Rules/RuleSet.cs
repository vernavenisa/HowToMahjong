using System;

namespace Mahjong.Model
{
    public sealed class RuleSet
    {
        public string Id { get; }
        public int SeatCount { get; }
        public TileSetDefinition TileSet { get; }
        internal Func<IPhase> CreateFirstPhase { get; }

        internal RuleSet(string id, int seatCount, TileSetDefinition tileSet, Func<IPhase> createFirstPhase)
        {
            Id = id;
            SeatCount = seatCount;
            TileSet = tileSet;
            CreateFirstPhase = createFirstPhase;
        }
    }
}

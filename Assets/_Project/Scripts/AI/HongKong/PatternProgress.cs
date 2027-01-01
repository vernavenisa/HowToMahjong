using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    public sealed class PatternProgress
    {
        public string Id { get; }
        public PatternStatus Status { get; }
        public PatternNote Note { get; }
        public int Faan { get; }
        public int TilesNeeded { get; }
        public TileKind? Kind { get; }

        public PatternProgress(string id, PatternStatus status, PatternNote note, int faan, int tilesNeeded = 0, TileKind? kind = null)
        {
            Id = id;
            Status = status;
            Note = note;
            Faan = faan;
            TilesNeeded = tilesNeeded;
            Kind = kind;
        }
    }
}

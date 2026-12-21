using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class HandReading
    {
        public HandForm Form { get; }
        public IReadOnlyList<ReadingSet> Sets { get; }
        public TileKind? Pair { get; }
        public IReadOnlyList<TileKind> Kinds { get; }

        public HandReading(HandForm form, IReadOnlyList<ReadingSet> sets, TileKind? pair, IReadOnlyList<TileKind> kinds)
        {
            Form = form;
            Sets = sets.ToArray();
            Pair = pair;
            Kinds = kinds;
        }
    }
}

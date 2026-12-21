using System.Collections.Generic;

namespace Mahjong.Model
{
    public interface IHandEvaluator
    {
        IReadOnlyList<HandReading> GetReadings(IReadOnlyList<TileKind> concealed, IReadOnlyList<Meld> melds);
    }
}

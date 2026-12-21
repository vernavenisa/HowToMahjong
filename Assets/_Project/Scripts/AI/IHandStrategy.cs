using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI
{
    public interface IHandStrategy
    {
        IReadOnlyList<ScoredAction> Rank(
            SeatView view, IReadOnlyList<PlayerAction> legalActions, AiProfile profile, HandMemory memory);
    }
}

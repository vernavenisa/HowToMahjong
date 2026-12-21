using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI
{
    public interface IPlayerAgent
    {
        PlayerAction Decide(SeatView view, IReadOnlyList<PlayerAction> legalActions);
    }
}

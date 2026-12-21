using System.Collections.Generic;

namespace Mahjong.Model
{
    internal interface ITurnActionRule
    {
        IEnumerable<PlayerAction> GetActions(HandState state, int seat);
        bool Handles(PlayerAction action);
        IPhase Apply(HandState state, PlayerAction action, TurnFlow flow);
    }
}

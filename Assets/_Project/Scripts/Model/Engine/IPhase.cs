using System.Collections.Generic;

namespace Mahjong.Model
{
    internal interface IPhase
    {
        IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat);
        IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions);
    }
}

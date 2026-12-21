using System.Collections.Generic;

namespace Mahjong.Model
{
    internal interface IClaimRule
    {
        int Priority { get; }
        bool AllowsSeveral { get; }
        IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer);
        bool Handles(PlayerAction action);
        IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow);
    }
}

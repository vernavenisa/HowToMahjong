using System.Collections.Generic;

namespace Mahjong.Model.HongKong
{
    internal sealed class WinTurnAction : ITurnActionRule
    {
        private readonly WinJudge _judge;

        public WinTurnAction(WinJudge judge)
        {
            _judge = judge;
        }

        public IEnumerable<PlayerAction> GetActions(HandState state, int seat)
        {
            if (_judge.JudgeSelfDraw(state, seat) != null) yield return new DeclareWinAction(seat);
        }

        public bool Handles(PlayerAction action) => action is DeclareWinAction;

        public IPhase Apply(HandState state, PlayerAction action, TurnFlow flow)
        {
            var score = _judge.JudgeSelfDraw(state, action.Seat);
            _judge.PayWinner(state, action.Seat, new[] { action.Seat }, state.Seats[action.Seat].Drawn.Value, score, null);
            return flow.EndAfterWin(state, action.Seat);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Mahjong.Model.Tests
{
    internal sealed class ScriptedPhase : IPhase
    {
        private readonly Func<int, PlayerAction[]> _legalActions;
        private readonly Func<HandState, IReadOnlyList<PlayerAction>, IPhase> _resolve;

        public ScriptedPhase(Func<int, PlayerAction[]> legalActions, Func<HandState, IReadOnlyList<PlayerAction>, IPhase> resolve)
        {
            _legalActions = legalActions;
            _resolve = resolve;
        }

        public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) => _legalActions(seat);

        public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions) => _resolve(state, actions);

        public static ScriptedPhase Automatic(Action<HandState> effect, IPhase next) =>
            new ScriptedPhase(_ => new PlayerAction[0], (state, _) =>
            {
                effect(state);
                return next;
            });

        public static ScriptedPhase PassFor(int[] seats, Func<HandState, IPhase> next = null) =>
            new ScriptedPhase(
                seat => Array.IndexOf(seats, seat) >= 0 ? new PlayerAction[] { new PassAction(seat) } : new PlayerAction[0],
                (state, _) => next?.Invoke(state));
    }
}

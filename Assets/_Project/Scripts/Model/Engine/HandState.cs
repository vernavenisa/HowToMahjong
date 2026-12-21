using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    internal sealed class HandState
    {
        private readonly Action<GameEvent> _raise;
        private readonly Dictionary<Type, IRuleState> _ruleStates = new Dictionary<Type, IRuleState>();
        private readonly List<int> _winners = new List<int>();
        private readonly int[] _payments;

        public IReadOnlyList<SeatState> Seats { get; }
        public Wall Wall { get; }
        public int DealerSeat { get; }
        public Wind RoundWind { get; }
        public Tile? Offered { get; set; }
        public IReadOnlyList<int> Winners => _winners;
        public IEnumerable<IRuleState> RuleStates => _ruleStates.Values;
        public HandOutcome Outcome => new HandOutcome(_winners, _payments);

        public HandState(int seatCount, Wall wall, HandSetup setup, Action<GameEvent> raise)
        {
            Seats = Enumerable.Range(0, seatCount).Select(_ => new SeatState()).ToArray();
            Wall = wall;
            DealerSeat = setup.DealerSeat;
            RoundWind = setup.RoundWind;
            _payments = new int[seatCount];
            _raise = raise;
        }

        public void Raise(GameEvent gameEvent) => _raise(gameEvent);

        public T RuleState<T>() where T : class, IRuleState, new()
        {
            if (!_ruleStates.TryGetValue(typeof(T), out var ruleState))
            {
                ruleState = new T();
                _ruleStates.Add(typeof(T), ruleState);
            }

            return (T)ruleState;
        }

        public int NextActiveSeat(int seat)
        {
            for (var offset = 1; offset <= Seats.Count; offset++)
            {
                var candidate = (seat + offset) % Seats.Count;
                if (Seats[candidate].IsActive) return candidate;
            }

            throw new InvalidOperationException("No active seats remain");
        }

        public void RecordWin(int seat, Tile winningTile, ScoreResult score, IReadOnlyList<int> payments)
        {
            _winners.Add(seat);
            for (var index = 0; index < _payments.Length; index++) _payments[index] += payments[index];
            Seats[seat].IsActive = false;
            Raise(new HandWonEvent(seat, winningTile, Seats[seat].Concealed, score, payments));
        }
    }
}

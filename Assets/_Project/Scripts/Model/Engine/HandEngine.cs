using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class HandEngine
    {
        private static readonly IReadOnlyList<PlayerAction> NoActions = Array.Empty<PlayerAction>();

        private readonly RuleSet _rules;
        private readonly List<(int Seat, Action<GameEvent> Listener)> _listeners = new List<(int, Action<GameEvent>)>();
        private readonly Queue<GameEvent> _events = new Queue<GameEvent>();
        private readonly SortedDictionary<int, IReadOnlyList<PlayerAction>> _pending = new SortedDictionary<int, IReadOnlyList<PlayerAction>>();
        private readonly SortedDictionary<int, PlayerAction> _submitted = new SortedDictionary<int, PlayerAction>();

        private IPhase _phase;
        private bool _isStarted;
        private bool _isDelivering;

        internal HandState State { get; }

        public IReadOnlyList<int> PendingSeats => _pending.Keys.ToArray();
        public bool IsFinished => Outcome != null;
        public HandOutcome Outcome { get; private set; }

        public HandEngine(RuleSet rules, HandSetup setup, IRandomSource random)
            : this(rules, setup, Wall.Shuffled(rules.TileSet, random)) { }

        internal HandEngine(RuleSet rules, HandSetup setup, Wall wall)
        {
            _rules = rules;
            State = new HandState(rules.SeatCount, wall, setup, _events.Enqueue);
        }

        public void Start()
        {
            if (_isStarted) throw new InvalidOperationException("The hand has already started");

            _isStarted = true;
            State.Raise(new HandStartedEvent(State.DealerSeat, State.RoundWind));
            Enter(_rules.CreateFirstPhase());
            DeliverEvents();
        }

        public IReadOnlyList<PlayerAction> LegalActions(int seat) =>
            _pending.TryGetValue(seat, out var actions) ? actions : NoActions;

        public void Submit(PlayerAction action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            var legalAction = LegalActions(action.Seat).FirstOrDefault(action.Equals);
            if (legalAction == null)
            {
                throw new InvalidOperationException($"{action.GetType().Name} is not legal for seat {action.Seat}");
            }

            _pending.Remove(action.Seat);
            _submitted.Add(action.Seat, legalAction);
            if (_pending.Count > 0) return;

            var actions = _submitted.Values.ToArray();
            _submitted.Clear();
            Enter(_phase.Resolve(State, actions));
            DeliverEvents();
        }

        public SeatView GetView(int seat) => new SeatView(State, seat);

        public void Subscribe(int seat, Action<GameEvent> listener) => _listeners.Add((seat, listener));

        private void Enter(IPhase phase)
        {
            while (phase != null)
            {
                _phase = phase;
                CollectLegalActions();
                if (_pending.Count > 0) return;
                phase = phase.Resolve(State, NoActions);
            }

            Outcome = State.Outcome;
            State.Raise(new HandEndedEvent(Outcome));
        }

        private void CollectLegalActions()
        {
            for (var seat = 0; seat < State.Seats.Count; seat++)
            {
                var actions = _phase.LegalActions(State, seat);
                if (actions.Count > 0) _pending.Add(seat, actions);
            }
        }

        private void DeliverEvents()
        {
            if (_isDelivering) return;

            var failures = new List<Exception>();
            _isDelivering = true;
            while (_events.Count > 0) Deliver(_events.Dequeue(), failures);
            _isDelivering = false;

            if (failures.Count > 0) throw new AggregateException("A game event listener failed", failures);
        }

        private void Deliver(GameEvent gameEvent, List<Exception> failures)
        {
            foreach (var (seat, listener) in _listeners.ToArray())
            {
                try
                {
                    listener(gameEvent.ViewedBy(seat));
                }
                catch (Exception exception)
                {
                    failures.Add(exception);
                }
            }
        }
    }
}

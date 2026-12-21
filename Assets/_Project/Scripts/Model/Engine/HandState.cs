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
        public IReadOnlyList<int> Scores { get; }
        public ClaimOffer Offer { get; set; }
        public int DiscardCount { get; private set; }
        public IReadOnlyList<int> Winners => _winners;
        public IEnumerable<IRuleState> RuleStates => _ruleStates.Values;
        public HandOutcome Outcome => new HandOutcome(_winners, _payments);

        public HandState(int seatCount, Wall wall, HandSetup setup, Action<GameEvent> raise)
        {
            Seats = Enumerable.Range(0, seatCount).Select(_ => new SeatState()).ToArray();
            Wall = wall;
            DealerSeat = setup.DealerSeat;
            RoundWind = setup.RoundWind;
            Scores = setup.Scores ?? new int[seatCount];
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

        public Wind SeatWind(int seat) => Wind.East + (seat - DealerSeat + Seats.Count) % Seats.Count;

        public int NextActiveSeat(int seat)
        {
            for (var offset = 1; offset <= Seats.Count; offset++)
            {
                var candidate = (seat + offset) % Seats.Count;
                if (Seats[candidate].IsActive) return candidate;
            }

            throw new InvalidOperationException("No active seats remain");
        }

        public bool TryDraw(int seat, DrawSource source, out Tile tile)
        {
            var hasTile = source == DrawSource.Front ? Wall.TryDrawFront(out tile) : Wall.TryDrawBack(out tile);
            if (!hasTile) return false;

            Seats[seat].Concealed.Add(tile);
            Raise(new TileDrawnEvent(seat, tile, source));
            return true;
        }

        public void RevealBonus(int seat, Tile tile)
        {
            Seats[seat].Concealed.Remove(tile);
            Seats[seat].Bonus.Add(tile);
            Raise(new BonusRevealedEvent(seat, tile));
        }

        public void Discard(int seat, Tile tile)
        {
            Seats[seat].Concealed.Remove(tile);
            Seats[seat].Discards.Add(tile);
            Seats[seat].Drawn = null;
            DiscardCount++;
            Raise(new TileDiscardedEvent(seat, tile));
        }

        public void AddClaimedMeld(ClaimMeldAction claim, TileKind kind, ClaimOffer offer)
        {
            var seat = Seats[claim.Seat];
            foreach (var tile in claim.FromHand) seat.Concealed.Remove(tile);
            Seats[offer.FromSeat].Discards.Remove(offer.Tile);

            var tiles = claim.FromHand.Append(offer.Tile).OrderBy(tile => tile.Kind.Rank).ToArray();
            AddMeld(claim.Seat, new Meld(claim.Type, kind, tiles, true, offer.FromSeat));
        }

        public void AddMeld(int seat, Meld meld)
        {
            Seats[seat].Melds.Add(meld);
            Raise(new MeldMadeEvent(seat, meld));
        }

        public void UpgradeMeld(int seat, Meld previous, Meld upgraded)
        {
            var melds = Seats[seat].Melds;
            melds[melds.IndexOf(previous)] = upgraded;
            Raise(new MeldUpgradedEvent(seat, previous, upgraded));
        }

        public void RecordWin(int seat, Tile winningTile, ScoreResult score, IReadOnlyList<int> payments)
        {
            _winners.Add(seat);
            for (var index = 0; index < _payments.Length; index++) _payments[index] += payments[index];
            Seats[seat].IsActive = false;
            Raise(new HandWonEvent(seat, winningTile, Seats[seat].Concealed, Seats[seat].Melds, score, payments));
        }
    }
}

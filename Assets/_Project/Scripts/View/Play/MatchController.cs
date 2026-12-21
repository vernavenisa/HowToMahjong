using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class MatchController : MonoBehaviour
    {
        private const int ViewerSeat = 0;
        private const int NoSeat = -1;

        [Header("Match")]
        [SerializeField, Tooltip("Opponents in turn order, starting on your right.")] private Opponent[] _opponents;
        [SerializeField, Range(1, HongKongOptions.MaximumRounds)] private int _rounds = 1;
        [SerializeField, Min(0), Tooltip("0 deals a different match every time.")] private int _seed = 0;
        [SerializeField] private PacingSettings _pacing;

        [Header("Views")]
        [SerializeField] private TableView _table;
        [SerializeField] private HumanPlayer _human;
        [SerializeField, Tooltip("You, right, across, left.")] private PlayerPanel[] _panels;
        [SerializeField] private CenterPanel _center;
        [SerializeField] private HandSummary _summary;

        private readonly Queue<GameEvent> _events = new Queue<GameEvent>();
        private readonly List<HandWonEvent> _wins = new List<HandWonEvent>();
        private TableState _state;
        private string[] _names;
        private AiPlayer[] _players;

        internal void Configure(
            Opponent[] opponents, PacingSettings pacing, TableView table, HumanPlayer human,
            PlayerPanel[] panels, CenterPanel center, HandSummary summary)
        {
            _opponents = opponents;
            _pacing = pacing;
            _table = table;
            _human = human;
            _panels = panels;
            _center = center;
            _summary = summary;
        }

        private async Awaitable Start()
        {
            try
            {
                while (true) await PlayMatch(destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
                // The scene closed while the game was waiting.
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }

        private async Awaitable PlayMatch(CancellationToken cancellation)
        {
            var seed = _seed != 0 ? (ulong)_seed : (ulong)DateTime.UtcNow.Ticks;
            var options = new HongKongOptions(rounds: _rounds);
            var rules = HongKongRules.Create(options);
            var match = new Match(rules, seed);

            _names = _opponents.Select(opponent => opponent.Name).Prepend(GameText.You).ToArray();
            _players = _opponents
                .Select((opponent, index) => new AiPlayer(new HongKongStrategy(options), opponent.Profile.ToProfile(), new SeededRandom(seed + (ulong)index + 1)))
                .Prepend(null)
                .ToArray();

            while (!match.IsFinished)
            {
                var position = match.Position;
                var engine = match.CreateNextHand();
                _state = new TableState(ViewerSeat, rules.SeatCount, rules.TileSet.CreateTiles().Count);
                await PlayHand(engine, position, cancellation);
                await ShowSummary(engine, match, cancellation);
            }
        }

        private async Awaitable PlayHand(HandEngine engine, MatchPosition position, CancellationToken cancellation)
        {
            _events.Clear();
            _wins.Clear();
            _table.Clear();
            _summary.Hide();
            _human.ShowMessage(string.Empty);
            _center.ShowRound(position.RoundWind);
            ShowPanels(engine.GetView(ViewerSeat));

            engine.Subscribe(ViewerSeat, _events.Enqueue);
            engine.Start();
            await PlayEvents(cancellation);

            while (!engine.IsFinished)
            {
                var claim = await SubmitDecisions(engine, cancellation);
                ExplainLostClaim(claim);
                await PlayEvents(cancellation);
            }
        }

        // Returns the player's claim on a discard, if they made one.
        private async Awaitable<PlayerAction> SubmitDecisions(HandEngine engine, CancellationToken cancellation)
        {
            PlayerAction claim = null;
            foreach (var seat in engine.PendingSeats.OrderBy(pending => pending == ViewerSeat ? 0 : 1))
            {
                var view = engine.GetView(seat);
                var isTurn = !view.OfferedBy.HasValue;
                if (isTurn) ShowPlaying(seat);

                var action = seat == ViewerSeat
                    ? await _human.Decide(engine.LegalActions(seat), view.Offered, cancellation)
                    : await Think(_players[seat], view, engine.LegalActions(seat), isTurn ? _pacing.Think : 0, cancellation);

                if (seat == ViewerSeat && !isTurn && !(action is PassAction)) claim = action;
                engine.Submit(action);
            }

            return claim;
        }

        private static async Awaitable<PlayerAction> Think(
            AiPlayer player, SeatView view, IReadOnlyList<PlayerAction> legalActions, float pause, CancellationToken cancellation)
        {
            if (pause > 0) await Awaitable.WaitForSecondsAsync(pause, cancellation);

            await Awaitable.BackgroundThreadAsync();
            try
            {
                return player.Decide(view, legalActions);
            }
            finally
            {
                await Awaitable.MainThreadAsync();
                cancellation.ThrowIfCancellationRequested();
            }
        }

        private async Awaitable PlayEvents(CancellationToken cancellation)
        {
            while (_events.Count > 0)
            {
                var gameEvent = _events.Dequeue();
                _state.Apply(gameEvent);
                _table.Show(_state, _pacing.Move);
                _center.ShowTilesLeft(_state.WallRemaining);
                ShowCall(gameEvent);

                var pause = _pacing.PauseAfter(gameEvent);
                if (pause > 0) await Awaitable.WaitForSecondsAsync(pause, cancellation);
            }
        }

        private void ShowCall(GameEvent gameEvent)
        {
            foreach (var panel in _panels) panel.HideCall();

            switch (gameEvent)
            {
                case BonusRevealedEvent revealed: PanelOf(revealed.Seat).ShowCall(GameText.Flower); break;
                case MeldMadeEvent made: PanelOf(made.Seat).ShowCall(GameText.NameOf(made.Meld)); break;
                case KongDeclaredEvent declared: PanelOf(declared.Seat).ShowCall(GameText.Kong); break;
                case HandWonEvent won:
                    _wins.Add(won);
                    PanelOf(won.Seat).ShowCall(GameText.Win);
                    break;
            }
        }

        private void ExplainLostClaim(PlayerAction claim)
        {
            if (claim == null) return;

            switch (_events.FirstOrDefault(gameEvent => gameEvent is MeldMadeEvent || gameEvent is HandWonEvent))
            {
                case MeldMadeEvent made when made.Seat != ViewerSeat:
                    _human.ShowMessage(GameText.TookPriority(_names[made.Seat], GameText.NameOf(made.Meld)));
                    break;
                case HandWonEvent won when won.Seat != ViewerSeat && !(claim is DeclareWinAction):
                    _human.ShowMessage(GameText.TookPriority(_names[won.Seat], GameText.Win));
                    break;
            }
        }

        private async Awaitable ShowSummary(HandEngine engine, Match match, CancellationToken cancellation)
        {
            var outcome = engine.Outcome;
            ShowPlaying(NoSeat);

            var title = outcome.IsDraw ? GameText.DrawTitle : GameText.WinTitle(outcome.Winners.Select(seat => _names[seat]).ToArray());
            var detail = outcome.IsDraw ? GameText.DrawDetail : string.Join("  ", _wins.Select(win => GameText.Faan(win.Score.Total)));
            await _summary.Show(
                title,
                detail,
                GameText.Payments(_names, outcome.Payments),
                match.IsFinished ? GameText.NewMatch : GameText.NextHand,
                cancellation);
        }

        private void ShowPanels(SeatView view)
        {
            for (var seat = 0; seat < view.Players.Count; seat++)
            {
                var player = view.Players[seat];
                PanelOf(seat).Show(TitleOf(seat), player.SeatWind, seat == view.DealerSeat, player.Score);
            }

            ShowPlaying(view.DealerSeat);
        }

        private void ShowPlaying(int playingSeat)
        {
            for (var seat = 0; seat < _panels.Length; seat++) PanelOf(seat).SetPlaying(seat == playingSeat);
        }

        private string TitleOf(int seat) =>
            seat == ViewerSeat ? GameText.You : $"{_names[seat]} ({_opponents[seat - 1].Profile.DisplayName})";

        private PlayerPanel PanelOf(int seat) => _panels[_state.PlaceOf(seat)];
    }
}

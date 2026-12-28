using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class HumanPlayer : MonoBehaviour
    {
        [SerializeField] private TableView _table;
        [SerializeField] private ActionBar _actionBar;
        [SerializeField] private MessageBanner _message;

        private AwaitableCompletionSource<PlayerAction> _decision;
        private IReadOnlyList<DiscardAction> _discards;
        private Tile? _selected;

        internal void Configure(TableView table, ActionBar actionBar, MessageBanner message)
        {
            _table = table;
            _actionBar = actionBar;
            _message = message;
        }

        private void Awake() => _table.TileClicked += OnTileClicked;

        private void OnDestroy()
        {
            if (_table != null) _table.TileClicked -= OnTileClicked;
        }

        public void ShowMessage(string message) => _message.Tell(message);

        public async Awaitable<PlayerAction> Decide(
            IReadOnlyList<PlayerAction> legalActions, Tile? offered, string turnMessage, CancellationToken cancellation)
        {
            var decision = new AwaitableCompletionSource<PlayerAction>();
            _decision = decision;
            _discards = legalActions.OfType<DiscardAction>().ToArray();
            _selected = null;

            _message.Ask(offered.HasValue ? GameText.Offer(offered.Value.Kind, ActionChoices.CallsIn(legalActions)) : turnMessage);
            _table.SetChoosable(_discards.Select(discard => discard.Tile).ToArray());
            _actionBar.Show(ActionChoices.For(legalActions, offered), Choose);

            using (cancellation.Register(() => decision.TrySetCanceled()))
            {
                return await decision.Awaitable;
            }
        }

        private void OnTileClicked(Tile tile)
        {
            if (_decision == null) return;

            var discard = _discards.FirstOrDefault(action => action.Tile == tile);
            if (discard == null) return;

            if (_selected == tile)
            {
                Choose(discard);
                return;
            }

            _selected = tile;
            _table.Select(tile);
            _message.Ask(GameText.TapAgain);
        }

        private void Choose(PlayerAction action)
        {
            var decision = _decision;
            if (decision == null) return;

            _decision = null;
            _message.Tell(action is PassAction ? GameText.Passed : string.Empty);
            _actionBar.Hide();
            _table.SetChoosable(System.Array.Empty<Tile>());
            decision.TrySetResult(action);
        }
    }
}

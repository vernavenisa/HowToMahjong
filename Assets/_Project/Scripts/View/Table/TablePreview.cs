using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using UnityEngine;

namespace Mahjong.View
{
    // Shows a hand in progress so the table can be judged before the game is playable.
    public sealed class TablePreview : MonoBehaviour
    {
        private const int ViewerSeat = 0;

        [SerializeField] private TableView _table;
        [SerializeField, Tooltip("Each number deals a different hand.")] private int _deal = 24;
        [SerializeField, Tooltip("How far into the hand to play."), Range(0, 200)] private int _decisions = 80;

        internal void Configure(TableView table)
        {
            _table = table;
        }

        private void Start() => ShowHand();

        [ContextMenu("Show Hand")]
        private void ShowHand()
        {
            var options = new HongKongOptions();
            var engine = new HandEngine(HongKongRules.Create(options), new HandSetup(ViewerSeat, Wind.East), new SeededRandom((ulong)_deal));
            var players = Enumerable.Range(0, HongKongRules.SeatCount)
                .Select(seat => new AiPlayer(new HongKongStrategy(options), AiProfiles.Casual, new SeededRandom((ulong)seat)))
                .ToArray();

            engine.Start();
            for (var decision = 0; !engine.IsFinished && !IsReadyToShow(engine, decision); decision++)
            {
                var seat = engine.PendingSeats[0];
                engine.Submit(players[seat].Decide(engine.GetView(seat), engine.LegalActions(seat)));
            }

            _table.Show(engine.GetView(ViewerSeat));
        }

        private bool IsReadyToShow(HandEngine engine, int decision) =>
            decision >= _decisions && engine.PendingSeats[0] == ViewerSeat && engine.GetView(ViewerSeat).Drawn.HasValue;
    }
}

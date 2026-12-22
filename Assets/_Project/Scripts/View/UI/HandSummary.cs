using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class HandSummary : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TileRow _tiles;
        [SerializeField] private TextTable _patterns;
        [SerializeField] private TMP_Text _total;
        [SerializeField] private TMP_Text _note;
        [SerializeField] private TextTable _scores;
        [SerializeField] private TMP_Text _payment;
        [SerializeField] private ActionButton _continue;

        internal void Configure(
            TMP_Text title, TileRow tiles, TextTable patterns, TMP_Text total, TMP_Text note,
            TextTable scores, TMP_Text payment, ActionButton continueButton)
        {
            _title = title;
            _tiles = tiles;
            _patterns = patterns;
            _total = total;
            _note = note;
            _scores = scores;
            _payment = payment;
            _continue = continueButton;
        }

        public async Awaitable Show(
            HandReport report, IReadOnlyList<string[]> scores, bool showLabels, string continueLabel, CancellationToken cancellation)
        {
            gameObject.SetActive(true);
            _title.text = report.Title;
            _tiles.Show(report.Hand.Groups, showLabels, report.Hand.WinningGroup, report.Hand.WinningTile);
            _patterns.Show(report.Patterns);
            _total.text = report.Total;
            _total.gameObject.SetActive(report.Total.Length > 0);
            _note.text = report.Note;
            _scores.Show(scores);
            _payment.text = report.Payment;

            await _continue.Pressed(continueLabel, cancellation);
            Hide();
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

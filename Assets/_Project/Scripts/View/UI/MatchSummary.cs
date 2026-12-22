using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class MatchSummary : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TextTable _standings;
        [SerializeField] private ActionButton _playAgain;

        internal void Configure(TMP_Text title, TextTable standings, ActionButton playAgain)
        {
            _title = title;
            _standings = standings;
            _playAgain = playAgain;
        }

        public async Awaitable Show(string title, IReadOnlyList<string[]> standings, CancellationToken cancellation)
        {
            gameObject.SetActive(true);
            _title.text = title;
            _standings.Show(standings);
            await _playAgain.Pressed(GameText.PlayAgain, cancellation);
            gameObject.SetActive(false);
        }
    }
}

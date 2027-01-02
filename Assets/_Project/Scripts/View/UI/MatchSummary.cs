using System;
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
        [SerializeField] private ActionButton _leave;

        internal void Configure(TMP_Text title, TextTable standings, ActionButton playAgain, ActionButton leave)
        {
            _title = title;
            _standings = standings;
            _playAgain = playAgain;
            _leave = leave;
        }

        public async Awaitable Show(string title, IReadOnlyList<string[]> standings, Action onLeave, CancellationToken cancellation)
        {
            gameObject.SetActive(true);
            _title.text = title;
            _standings.Show(standings);
            _leave.Show(GameText.LeaveGame, onLeave);
            await _playAgain.Pressed(GameText.PlayAgain, cancellation);
            gameObject.SetActive(false);
        }
    }
}

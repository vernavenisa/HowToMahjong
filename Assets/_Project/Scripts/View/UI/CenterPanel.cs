using Mahjong.Model;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class CenterPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text _round;
        [SerializeField] private TMP_Text _tilesLeft;

        internal void Configure(TMP_Text round, TMP_Text tilesLeft)
        {
            _round = round;
            _tilesLeft = tilesLeft;
        }

        public void ShowRound(Wind wind) => _round.text = GameText.RoundOf(wind);

        public void ShowTilesLeft(int count) => _tilesLeft.text = GameText.TilesLeft(count);
    }
}

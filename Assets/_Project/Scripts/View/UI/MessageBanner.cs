using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    // Says what is happening, in the middle of the table. A bright border means the game is waiting for the player.
    public sealed class MessageBanner : MonoBehaviour
    {
        [SerializeField] private Image _border;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Color _waitingForPlayer = new Color(0.96f, 0.80f, 0.45f);
        [SerializeField] private Color _telling = new Color(0.07f, 0.11f, 0.16f);

        internal void Configure(Image border, TMP_Text text)
        {
            _border = border;
            _text = text;
        }

        public void Tell(string message) => Show(message, _telling);

        public void Ask(string message) => Show(message, _waitingForPlayer);

        private void Show(string message, Color border)
        {
            _text.text = message;
            _border.color = border;
            gameObject.SetActive(message.Length > 0);
        }
    }
}

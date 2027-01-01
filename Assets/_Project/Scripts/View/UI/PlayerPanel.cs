using Mahjong.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    public sealed class PlayerPanel : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _details;
        [SerializeField] private CallBubble _call;
        [SerializeField] private Color _waiting = new Color(0.05f, 0.09f, 0.13f, 0.75f);
        [SerializeField] private Color _playing = new Color(0.72f, 0.47f, 0.10f, 0.92f);

        internal void Configure(Image background, TMP_Text nameText, TMP_Text details, CallBubble call)
        {
            _background = background;
            _name = nameText;
            _details = details;
            _call = call;
        }

        public void Show(string playerName, Wind seatWind, bool isDealer, int score)
        {
            _name.text = playerName;
            _details.text = $"{seatWind}{(isDealer ? $" ({GameText.Dealer.ToLowerInvariant()})" : string.Empty)}  {score}";
            HideCall();
        }

        public void SetPlaying(bool isPlaying) => _background.color = isPlaying ? _playing : _waiting;

        public void ShowCall(string call) => _call.Say(call);

        public void HideCall() => _call.Hide();
    }
}

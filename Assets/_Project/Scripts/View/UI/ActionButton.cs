using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    public sealed class ActionButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;

        internal void Configure(Button button, TMP_Text label)
        {
            _button = button;
            _label = label;
        }

        public void Show(string label, Action onPressed)
        {
            _label.text = label;
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => onPressed());
            gameObject.SetActive(true);
        }

        // Shows the button and waits for a press.
        public async Awaitable Pressed(string label, CancellationToken cancellation)
        {
            var pressed = new AwaitableCompletionSource();
            using (cancellation.Register(() => pressed.TrySetCanceled()))
            {
                Show(label, () => pressed.TrySetResult());
                await pressed.Awaitable;
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

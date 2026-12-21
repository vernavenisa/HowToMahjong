using System.Threading;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class HandSummary : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _detail;
        [SerializeField] private TMP_Text _payments;
        [SerializeField] private ActionButton _continue;

        internal void Configure(TMP_Text title, TMP_Text detail, TMP_Text payments, ActionButton continueButton)
        {
            _title = title;
            _detail = detail;
            _payments = payments;
            _continue = continueButton;
        }

        public async Awaitable Show(string title, string detail, string payments, string continueLabel, CancellationToken cancellation)
        {
            _title.text = title;
            _detail.text = detail;
            _payments.text = payments;

            var pressed = new AwaitableCompletionSource();
            using (cancellation.Register(() => pressed.TrySetCanceled()))
            {
                _continue.Show(continueLabel, () => pressed.TrySetResult());
                gameObject.SetActive(true);
                await pressed.Awaitable;
            }

            gameObject.SetActive(false);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

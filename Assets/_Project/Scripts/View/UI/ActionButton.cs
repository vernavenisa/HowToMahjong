using System;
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

        public void Hide() => gameObject.SetActive(false);
    }
}

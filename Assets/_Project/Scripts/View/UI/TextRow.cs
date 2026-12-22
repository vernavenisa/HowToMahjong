using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class TextRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text[] _cells;

        internal void Configure(TMP_Text[] cells) => _cells = cells;

        public void Show(IReadOnlyList<string> values)
        {
            for (var index = 0; index < _cells.Length; index++) _cells[index].text = values[index];
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

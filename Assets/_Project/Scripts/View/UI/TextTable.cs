using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class TextTable : MonoBehaviour
    {
        [SerializeField] private List<TextRow> _rows = new List<TextRow>();

        internal void Configure(TextRow firstRow) => _rows = new List<TextRow> { firstRow };

        public void Show(IReadOnlyList<string[]> rows)
        {
            while (_rows.Count < rows.Count) _rows.Add(Instantiate(_rows[0], transform));

            for (var index = 0; index < _rows.Count; index++)
            {
                if (index < rows.Count) _rows[index].Show(rows[index]);
                else _rows[index].Hide();
            }

            gameObject.SetActive(rows.Count > 0);
        }
    }
}

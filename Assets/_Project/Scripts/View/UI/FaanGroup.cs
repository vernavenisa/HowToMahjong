using System;
using System.Collections.Generic;
using Mahjong.AI.HongKong;
using UnityEngine;

namespace Mahjong.View
{
    // One labelled section of the faan tray.
    public sealed class FaanGroup : MonoBehaviour
    {
        [SerializeField] private PatternStatus _status;
        [SerializeField] private List<FaanRowView> _rows = new List<FaanRowView>();

        public PatternStatus Status => _status;

        internal void Configure(PatternStatus status, FaanRowView firstRow)
        {
            _status = status;
            _rows = new List<FaanRowView> { firstRow };
        }

        public void Show(IReadOnlyList<FaanRow> rows, Action<string> onTapped)
        {
            while (_rows.Count < rows.Count) _rows.Add(Instantiate(_rows[0], transform));

            for (var index = 0; index < _rows.Count; index++)
            {
                if (index < rows.Count) _rows[index].Show(rows[index], onTapped);
                else _rows[index].Hide();
            }

            gameObject.SetActive(rows.Count > 0);
        }
    }
}

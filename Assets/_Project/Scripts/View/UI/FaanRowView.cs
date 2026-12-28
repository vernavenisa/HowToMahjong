using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    public sealed class FaanRowView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _worth;
        [SerializeField] private TMP_Text _note;

        internal void Configure(Button button, TMP_Text title, TMP_Text worth, TMP_Text note)
        {
            _button = button;
            _name = title;
            _worth = worth;
            _note = note;
        }

        public void Show(FaanRow row, Action<string> onTapped)
        {
            _name.text = $"<u>{row.Name}</u>";
            _worth.text = row.Worth;
            _note.text = row.Note;
            _note.gameObject.SetActive(row.Note.Length > 0);
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => onTapped(row.Id));
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

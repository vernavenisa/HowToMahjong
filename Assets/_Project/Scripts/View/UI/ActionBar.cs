using System;
using System.Collections.Generic;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class ActionBar : MonoBehaviour
    {
        [SerializeField] private List<ActionButton> _buttons = new List<ActionButton>();

        internal void Configure(ActionButton firstButton)
        {
            _buttons = new List<ActionButton> { firstButton };
        }

        public void Show(IReadOnlyList<ActionChoice> choices, Action<PlayerAction> onChosen)
        {
            while (_buttons.Count < choices.Count) _buttons.Add(Instantiate(_buttons[0], transform));

            for (var index = 0; index < _buttons.Count; index++)
            {
                if (index >= choices.Count)
                {
                    _buttons[index].Hide();
                    continue;
                }

                var choice = choices[index];
                _buttons[index].Show(choice.Label, () => onChosen(choice.Action));
            }
        }

        public void Hide() => Show(Array.Empty<ActionChoice>(), null);
    }
}

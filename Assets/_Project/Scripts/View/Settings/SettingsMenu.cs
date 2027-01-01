using System;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    [RequireComponent(typeof(PausesPlay))]
    public sealed class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private ActionButton _open;
        [SerializeField] private Slider _speed;
        [SerializeField] private Toggle _tileLabels;
        [SerializeField] private ActionButton _close;
        [SerializeField] private ActionButton _leave;

        internal void Configure(ActionButton open, Slider speed, Toggle tileLabels, ActionButton close, ActionButton leave)
        {
            _open = open;
            _speed = speed;
            _tileLabels = tileLabels;
            _close = close;
            _leave = leave;
        }

        // Without somewhere to go, there is no button for leaving.
        public void Bind(Preferences preferences, Action onLeave = null)
        {
            _speed.SetValueWithoutNotify(preferences.Speed);
            _speed.onValueChanged.AddListener(speed => preferences.Speed = speed);
            _tileLabels.SetIsOnWithoutNotify(preferences.ShowTileLabels);
            _tileLabels.onValueChanged.AddListener(isOn => preferences.ShowTileLabels = isOn);

            _open.Show(GameText.Settings, () => gameObject.SetActive(true));
            _close.Show(GameText.Done, () =>
            {
                preferences.Save();
                gameObject.SetActive(false);
            });

            if (onLeave == null) _leave.Hide();
            else _leave.Show(GameText.LeaveGame, () =>
            {
                preferences.Save();
                onLeave();
            });
        }
    }
}

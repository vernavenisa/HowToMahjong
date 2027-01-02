using System;
using UnityEngine;

namespace Mahjong.View
{
    // The player's own choices, remembered between games.
    public sealed class Preferences
    {
        private const string SpeedKey = "speed";
        private const string TileLabelsKey = "tile-labels";

        private readonly IPreferenceStore _store;
        private float _speed;
        private bool _showTileLabels;

        public event Action Changed;

        public Preferences(IPreferenceStore store, float defaultSpeed, bool defaultShowTileLabels)
        {
            _store = store;
            _speed = Mathf.Clamp01(store.Get(SpeedKey, defaultSpeed));
            _showTileLabels = store.Get(TileLabelsKey, ToNumber(defaultShowTileLabels)) > 0;
        }

        public static Preferences ForThisDevice(float defaultSpeed) => new Preferences(new DevicePreferenceStore(), defaultSpeed, true);

        // From 0, the slowest, to 1, the fastest.
        public float Speed
        {
            get => _speed;
            set
            {
                _speed = Mathf.Clamp01(value);
                _store.Set(SpeedKey, _speed);
                Changed?.Invoke();
            }
        }

        public bool ShowTileLabels
        {
            get => _showTileLabels;
            set
            {
                if (_showTileLabels == value) return;

                _showTileLabels = value;
                _store.Set(TileLabelsKey, ToNumber(value));
                Changed?.Invoke();
            }
        }

        public void Save() => _store.Save();

        private static float ToNumber(bool value) => value ? 1 : 0;
    }
}

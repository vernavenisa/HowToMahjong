using UnityEngine;

namespace Mahjong.View
{
    public sealed class DevicePreferenceStore : IPreferenceStore
    {
        public float Get(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);
        public void Set(string key, float value) => PlayerPrefs.SetFloat(key, value);
        public void Save() => PlayerPrefs.Save();
    }
}

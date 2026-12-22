using System.Collections.Generic;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class PreferencesTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void StartsWithTheDefaults()
        {
            var preferences = new Preferences(new MemoryStore(), 0.2f, true);

            Assert.AreEqual(0.2f, preferences.Speed, Tolerance);
            Assert.IsTrue(preferences.ShowTileLabels);
        }

        [Test]
        public void RemembersChanges()
        {
            var store = new MemoryStore();
            var preferences = new Preferences(store, 0.2f, true) { Speed = 0.7f, ShowTileLabels = false };
            preferences.Save();

            var reloaded = new Preferences(store, 0.2f, true);
            Assert.AreEqual(0.7f, reloaded.Speed, Tolerance);
            Assert.IsFalse(reloaded.ShowTileLabels);
            Assert.IsTrue(store.IsSaved);
        }

        [Test]
        public void KeepsSpeedInRange()
        {
            var preferences = new Preferences(new MemoryStore(), 0.2f, true) { Speed = 4 };

            Assert.AreEqual(1, preferences.Speed, Tolerance);
        }

        [Test]
        public void SaysWhenSomethingChanges()
        {
            var changes = 0;
            var preferences = new Preferences(new MemoryStore(), 0.2f, true);
            preferences.Changed += () => changes++;

            preferences.ShowTileLabels = false;
            preferences.ShowTileLabels = false;

            Assert.AreEqual(1, changes);
        }

        [Test]
        public void SpeedBlendsBetweenTheTwoEnds()
        {
            var slow = new SpeedPreset(4, 2);
            var fast = new SpeedPreset(1, 0.5f);

            Assert.AreEqual(4, slow.BlendedWith(fast, 0).PauseScale, Tolerance);
            Assert.AreEqual(2, slow.BlendedWith(fast, 0.5f).PauseScale, Tolerance);
            Assert.AreEqual(1, slow.BlendedWith(fast, 0.5f).MoveScale, Tolerance);
            Assert.AreEqual(1, slow.BlendedWith(fast, 1).PauseScale, Tolerance);
        }

        private sealed class MemoryStore : IPreferenceStore
        {
            private readonly Dictionary<string, float> _values = new Dictionary<string, float>();

            public bool IsSaved { get; private set; }

            public float Get(string key, float fallback) => _values.TryGetValue(key, out var value) ? value : fallback;
            public void Set(string key, float value) => _values[key] = value;
            public void Save() => IsSaved = true;
        }
    }
}

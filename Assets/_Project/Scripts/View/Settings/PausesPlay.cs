using UnityEngine;

namespace Mahjong.View
{
    // Stops game time while this object is showing. Several can overlap.
    public sealed class PausesPlay : MonoBehaviour
    {
        private static int _showing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearCount()
        {
            _showing = 0;
            Time.timeScale = 1;
        }

        private void OnEnable() => Count(1);

        private void OnDisable() => Count(-1);

        private static void Count(int change)
        {
            _showing += change;
            Time.timeScale = _showing > 0 ? 0 : 1;
        }
    }
}

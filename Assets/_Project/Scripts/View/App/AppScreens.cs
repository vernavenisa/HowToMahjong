using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mahjong.View
{
    public static class AppScreens
    {
        private const int FramesPerSecond = 60;

        // Phones run at 30 unless asked for more.
        [RuntimeInitializeOnLoadMethod]
        private static void SetFrameRate() => Application.targetFrameRate = FramesPerSecond;

        public static void Open(AppScreen screen) => SceneManager.LoadScene(screen.ToString());
    }
}

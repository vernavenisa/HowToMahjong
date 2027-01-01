using UnityEngine.SceneManagement;

namespace Mahjong.View
{
    public static class AppScreens
    {
        public static void Open(AppScreen screen) => SceneManager.LoadScene(screen.ToString());
    }
}

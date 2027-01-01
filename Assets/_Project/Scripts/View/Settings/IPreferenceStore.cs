namespace Mahjong.View
{
    public interface IPreferenceStore
    {
        float Get(string key, float fallback);
        void Set(string key, float value);
        void Save();
    }
}

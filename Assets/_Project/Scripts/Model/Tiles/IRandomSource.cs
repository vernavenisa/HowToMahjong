namespace Mahjong.Model
{
    public interface IRandomSource
    {
        int Next(int exclusiveMax);
    }
}

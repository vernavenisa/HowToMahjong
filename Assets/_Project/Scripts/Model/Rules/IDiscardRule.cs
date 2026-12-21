namespace Mahjong.Model
{
    internal interface IDiscardRule
    {
        bool Allows(HandState state, int seat, Tile tile);
    }
}

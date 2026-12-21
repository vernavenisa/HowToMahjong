namespace Mahjong.Model
{
    public abstract class GameEvent
    {
        public virtual GameEvent ViewedBy(int seat) => this;
    }
}

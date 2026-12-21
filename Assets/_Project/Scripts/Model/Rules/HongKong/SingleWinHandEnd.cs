namespace Mahjong.Model.HongKong
{
    internal sealed class SingleWinHandEnd : IHandEndRule
    {
        public IPhase AfterWin(HandState state, int lastSeat, TurnFlow flow) => null;

        public IPhase AfterExhaustion(HandState state) => null;
    }
}

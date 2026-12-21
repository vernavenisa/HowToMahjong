namespace Mahjong.Model
{
    internal interface IHandEndRule
    {
        IPhase AfterWin(HandState state, int lastSeat, TurnFlow flow);
        IPhase AfterExhaustion(HandState state);
    }
}

namespace Mahjong.Model
{
    public sealed class HandEndedEvent : GameEvent
    {
        public HandOutcome Outcome { get; }

        public HandEndedEvent(HandOutcome outcome)
        {
            Outcome = outcome;
        }
    }
}

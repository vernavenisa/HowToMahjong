namespace Mahjong.View
{
    // The steps for showing one event, in seconds: announce it, move the tiles, then hold.
    public readonly struct EventBeats
    {
        public float Announce { get; }
        public float Move { get; }
        public float Hold { get; }
        public float Total => Announce + Move + Hold;

        public EventBeats(float announce, float move, float hold)
        {
            Announce = announce;
            Move = move;
            Hold = hold;
        }

        public EventBeats Scaled(float pauses, float moves) => new EventBeats(Announce * pauses, Move * moves, Hold * pauses);
    }
}

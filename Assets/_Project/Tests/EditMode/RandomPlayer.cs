using System;

namespace Mahjong.Model.Tests
{
    internal static class RandomPlayer
    {
        public static void Play(HandEngine engine, IRandomSource random, Action afterEachAction = null)
        {
            while (!engine.IsFinished)
            {
                var seat = engine.PendingSeats[0];
                var actions = engine.LegalActions(seat);
                engine.Submit(actions[random.Next(actions.Count)]);
                afterEachAction?.Invoke();
            }
        }
    }
}

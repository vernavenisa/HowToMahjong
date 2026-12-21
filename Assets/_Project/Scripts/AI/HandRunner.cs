using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI
{
    public static class HandRunner
    {
        public static void PlayToEnd(HandEngine engine, IReadOnlyList<IPlayerAgent> agents)
        {
            while (!engine.IsFinished)
            {
                var seat = engine.PendingSeats[0];
                engine.Submit(agents[seat].Decide(engine.GetView(seat), engine.LegalActions(seat)));
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.View.Tests
{
    internal static class TestHands
    {
        public static IEnumerable<HandEngine> Play(int count, Action<HandEngine> beforeStart, Action<HandEngine> afterEachAction)
        {
            var options = new HongKongOptions();
            var rules = HongKongRules.Create(options);
            var players = Enumerable.Range(0, HongKongRules.SeatCount)
                .Select(seat => new AiPlayer(new HongKongStrategy(options), AiProfiles.Beginner, new SeededRandom((ulong)seat)))
                .ToArray();

            for (var hand = 1; hand <= count; hand++)
            {
                var engine = new HandEngine(rules, new HandSetup(hand % HongKongRules.SeatCount, Wind.East), new SeededRandom((ulong)hand));
                beforeStart(engine);
                engine.Start();
                afterEachAction(engine);
                while (!engine.IsFinished)
                {
                    var seat = engine.PendingSeats[0];
                    engine.Submit(players[seat].Decide(engine.GetView(seat), engine.LegalActions(seat)));
                    afterEachAction(engine);
                }

                yield return engine;
            }
        }
    }
}

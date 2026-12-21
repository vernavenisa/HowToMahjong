using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongSoakTests
    {
        private const int Hands = 1000;
        private const int Matches = 20;
        private const int TileCount = 144;

        [Test]
        public void TilesAreNeverLostOrDuplicated()
        {
            ForEachHand((engine, random) => RandomPlayer.Play(engine, random, () =>
            {
                var ids = TileAudit.AllIds(engine.State);
                Assert.AreEqual(TileCount, ids.Count);
                Assert.AreEqual(TileCount, ids.Distinct().Count());
            }));
        }

        [Test]
        public void PaymentsAlwaysSumToZero()
        {
            ForEachHand((engine, random) =>
            {
                RandomPlayer.Play(engine, random);
                Assert.AreEqual(0, engine.Outcome.Payments.Sum());
            });
        }

        [Test]
        public void SomeRandomGamesAreWonAndSomeDrawn()
        {
            var draws = 0;
            ForEachHand((engine, random) =>
            {
                RandomPlayer.Play(engine, random);
                if (engine.Outcome.IsDraw) draws++;
            });

            Assert.That(draws, Is.InRange(1, Hands - 1));
        }

        [Test]
        public void SeatsNeverReceiveHiddenTiles()
        {
            ForEachHand((engine, random) =>
            {
                for (var seat = 0; seat < HongKongRules.SeatCount; seat++) CheckEventsSeenBy(engine, seat);
                engine.Start();
                RandomPlayer.Play(engine, random);
            }, false);
        }

        [Test]
        public void SameSeedAndActionsGiveSameEvents()
        {
            for (ulong seed = 1; seed <= Matches; seed++) CollectionAssert.AreEqual(Transcript(seed), Transcript(seed));
        }

        [Test]
        public void RandomMatchFinishes()
        {
            var rules = HongKongRules.Create(new HongKongOptions(minimumFaan: 0, rounds: 1, dealerStaysOnDraw: false));
            for (ulong seed = 1; seed <= Matches; seed++)
            {
                var match = new Match(rules, seed);
                var random = new SeededRandom(seed);
                while (!match.IsFinished)
                {
                    var engine = match.CreateNextHand();
                    engine.Start();
                    RandomPlayer.Play(engine, random);
                }

                Assert.AreEqual(0, match.Scores.Sum());
            }
        }

        private static RuleSet CreateRules() => HongKongRules.Create(new HongKongOptions(minimumFaan: 0, rounds: 1));

        private static void ForEachHand(Action<HandEngine, IRandomSource> play, bool start = true)
        {
            var rules = CreateRules();
            for (ulong seed = 1; seed <= Hands; seed++)
            {
                var random = new SeededRandom(seed);
                var engine = new HandEngine(rules, new HandSetup(0, Wind.East), random);
                if (start) engine.Start();
                play(engine, random);
            }
        }

        private static void CheckEventsSeenBy(HandEngine engine, int viewer)
        {
            engine.Subscribe(viewer, gameEvent =>
            {
                if (gameEvent is TileDrawnEvent drawn) Assert.AreEqual(drawn.Seat == viewer, drawn.Tile.HasValue);
                if (gameEvent is MeldMadeEvent made) Assert.AreEqual(made.Meld.IsExposed || made.Seat == viewer, made.Meld.Tiles.Count > 0);
                if (gameEvent is TilesDealtEvent dealt) Assert.AreEqual(dealt.Seat == viewer, dealt.Tiles.Count > 0);
            });
        }

        private static List<string> Transcript(ulong seed)
        {
            var random = new SeededRandom(seed);
            var engine = new HandEngine(CreateRules(), new HandSetup(0, Wind.East), random);
            var transcript = new List<string>();
            engine.Subscribe(0, gameEvent => transcript.Add(Describe(gameEvent)));
            engine.Start();
            RandomPlayer.Play(engine, random);
            return transcript;
        }

        private static string Describe(object value)
        {
            switch (value)
            {
                case null: return "none";
                case string text: return text;
                case IEnumerable items: return $"[{string.Join(", ", items.Cast<object>().Select(Describe))}]";
            }

            var type = value.GetType();
            if (type.IsValueType) return value.ToString();
            return $"{type.Name}({string.Join(" ", type.GetProperties().Select(property => Describe(property.GetValue(value))))})";
        }
    }
}

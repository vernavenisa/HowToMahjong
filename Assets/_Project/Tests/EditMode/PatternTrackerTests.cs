using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class PatternTrackerTests
    {
        private static readonly string[] DependsOnTheWin =
        {
            HongKongPatterns.SelfDraw, HongKongPatterns.LastTile, HongKongPatterns.RobbingKong, HongKongPatterns.KongReplacement,
            HongKongPatterns.DoubleKongReplacement, HongKongPatterns.HeavenlyHand, HongKongPatterns.EarthlyHand
        };

        private readonly HongKongOptions _options = new HongKongOptions();
        private PatternTracker _tracker;

        [SetUp]
        public void SetUp() => _tracker = new PatternTracker(_options);

        [Test]
        public void ReportsEveryPatternOnce()
        {
            var progress = _tracker.Track(Hand("1d 4d 7d 2b 5b 8b 3c 6c 9c E S W N"));

            CollectionAssert.AreEquivalent(
                HongKongPatterns.AllIds.Where(id => id != HongKongPatterns.SevenPairs), progress.Patterns.Select(pattern => pattern.Id));
        }

        [Test]
        public void HiddenDragonPungIsHeldUntilBrokenUp()
        {
            var held = Find(Hand("R R R 1d 2d 3d 4b 5b 6b 7c 8c 9c E"), HongKongPatterns.DragonSet);
            var broken = Find(Hand("R R 1d 2d 3d 4b 5b 6b 7c 8c 9c E E"), HongKongPatterns.DragonSet);

            Assert.AreEqual(PatternStatus.Have, held.Status);
            Assert.AreEqual(PatternStatus.Close, broken.Status);
            Assert.AreEqual(1, broken.TilesNeeded);
            Assert.AreEqual(TileCategory.Dragon, broken.Kind.Value.Category);
        }

        [Test]
        public void ASingleDragonIsNotClose() =>
            Assert.AreEqual(PatternStatus.Possible, Find(Hand("R 1d 2d 3d 4b 5b 6b 7c 8c 9c E E S"), HongKongPatterns.DragonSet).Status);

        [Test]
        public void EachDragonPungCounts()
        {
            var progress = _tracker.Track(Hand("R R R G G G 1d 2d 3d 4b 5b 7c 9c"));

            Assert.AreEqual(2, progress.Patterns.Single(pattern => pattern.Id == HongKongPatterns.DragonSet).Faan);
        }

        [Test]
        public void CallingAPungRulesOutConcealedAndChows()
        {
            var hand = Hand("1d 2d 3d 4b 5b 6b 7c 8c 9c E", melds: Pung(TileCategory.Dots, 5));

            Assert.AreEqual(PatternNote.CalledASet, Find(hand, HongKongPatterns.ConcealedHand).Note);
            Assert.AreEqual(PatternNote.HasPung, Find(hand, HongKongPatterns.AllSequences).Note);
            Assert.AreEqual(PatternNote.CalledASet, Find(hand, HongKongPatterns.ThirteenOrphans).Note);
            Assert.AreNotEqual(PatternStatus.Impossible, Find(hand, HongKongPatterns.AllTriplets).Status);
        }

        [Test]
        public void SetsInTwoSuitsRuleOutOneSuit()
        {
            var hand = Hand("1d 2d 3d 4d 5d 6d 7d", melds: Pung(TileCategory.Dots, 9).Concat(Pung(TileCategory.Bamboo, 2)).ToArray());

            Assert.AreEqual(PatternNote.HasOtherSet, Find(hand, HongKongPatterns.MixedOneSuit).Note);
        }

        [Test]
        public void CountsTilesNeededForAHandPattern()
        {
            var mixed = Find(Hand("1d 1d 2d 3d 4d 5d 6d 7d 8d 9d E E E"), HongKongPatterns.MixedOneSuit);

            Assert.AreEqual(PatternStatus.Close, mixed.Status);
            Assert.AreEqual(1, mixed.TilesNeeded);
        }

        [Test]
        public void SevenPairsAreTrackedWhenAllowed()
        {
            _tracker = new PatternTracker(new HongKongOptions(allowSevenPairs: true));

            Assert.AreEqual(1, Find(Hand("1d 1d 3d 3d 5d 5d 2b 2b 4b 4b 6b 6b E"), HongKongPatterns.SevenPairs).TilesNeeded);
        }

        [Test]
        public void SeatWindIsLostWhenItsTilesAreGone()
        {
            var hand = Hand("S 2d 3d 4b 5b 6b 7c 8c 9c 1d 1d 1d 2c");
            hand.Gone = new[] { South, South };

            Assert.AreEqual(PatternNote.TilesGone, Find(hand, HongKongPatterns.SeatWind).Note);
        }

        [Test]
        public void FlowersFollowTheSeat()
        {
            var hand = Hand("1d 4d 7d 2b 5b 8b 3c 6c 9c E S W N");
            Assert.AreEqual(PatternNote.LostByFlower, Find(hand, HongKongPatterns.NoBonus).Note);

            hand.Bonus = new[] { new TileKind(TileCategory.Flower, 2) };
            hand.OthersBonus = new[] { new TileKind(TileCategory.Season, 2) };

            Assert.AreEqual(PatternStatus.Have, Find(hand, HongKongPatterns.OwnFlower).Status);
            Assert.AreEqual(PatternNote.TakenByAnother, Find(hand, HongKongPatterns.OwnSeason).Note);
            Assert.AreEqual(PatternNote.DrewFlower, Find(hand, HongKongPatterns.NoBonus).Note);
        }

        [Test]
        public void KnowsWhenAHandIsCompleteButTooSmall()
        {
            var hand = Hand("1d 2d 3d 4d 5d 6d 2b 3b 4b R R", melds: Pung(TileCategory.Bamboo, 9));
            hand.Bonus = new[] { new TileKind(TileCategory.Flower, 1) };
            hand.Drawn = new TileKind(TileCategory.Dragon, 1);

            var progress = _tracker.Track(hand);

            Assert.IsTrue(progress.IsComplete);
            Assert.AreEqual(1, progress.Faan);
        }

        [TestCase("1d 3d 3d 3d 6d 7d 2b", "7d 8d 9d|5d 5d 5d", 3)]
        [TestCase("4d 5d 2c 3c 3c 4c 5c 5c 5c 6c 6c", "7c 8c 9c", 3)]
        public void MixedOneSuitNeedsItsHonorsToo(string tiles, string melds, int expected)
        {
            var hand = Hand(tiles, melds.Split('|').Select(Set).ToArray());

            Assert.AreEqual(expected, Find(hand, HongKongPatterns.MixedOneSuit).TilesNeeded);
        }

        [Test]
        public void MixedTerminalsNeedBothKinds() =>
            Assert.AreEqual(8, Find(Hand("3d 3d 4d 6d 7d 8b W W N R R G P"), HongKongPatterns.MixedTerminals).TilesNeeded);

        [Test]
        public void TilesNeededMatchesTryingEveryHand()
        {
            const int farthestChecked = 6;
            var random = new Random(7);
            var checkedHands = 0;
            for (var hand = 0; hand < 15; hand++)
            {
                var deck = Enumerable.Range(0, 34 * 4).Select(tile => TileCounts.KindAt(tile / 4)).Where(kind => kind.IsHonor || kind.Category == TileCategory.Dots || random.Next(4) == 0)
                    .OrderBy(_ => random.Next()).ToArray();
                var tracked = Hand("1d");
                tracked.Concealed = deck.Take(13).ToArray();
                tracked.Gone = deck.Skip(13).Take(30).ToArray();

                var expected = FewestTilesForMixedOneSuit(tracked);
                var actual = Find(tracked, HongKongPatterns.MixedOneSuit);
                if (expected > farthestChecked) continue;

                checkedHands++;
                Assert.AreEqual(expected, actual.TilesNeeded, string.Join(" ", tracked.Concealed));
            }

            Assert.Greater(checkedHands, 5);
        }

        [Test]
        public void CountsFaanFromHowTheTileWasDrawn()
        {
            var hand = Hand("1d 2d 3d 4d 5d 6d 2b 3b 4b R R", melds: Pung(TileCategory.Bamboo, 9));
            hand.Bonus = new[] { new TileKind(TileCategory.Flower, 1) };
            hand.Drawn = new TileKind(TileCategory.Dragon, 1);
            hand.KongStreak = 1;
            hand.IsLastTile = true;

            Assert.AreEqual(3, _tracker.Track(hand).Faan);
        }

        [Test]
        public void ADealtWinIsWorthTheLimit()
        {
            var hand = Hand("1d 2d 3d 4d 5d 6d 2b 3b 4b 7c 7c 7c R R");
            hand.Drawn = new TileKind(TileCategory.Dragon, 1);
            hand.IsDealer = true;
            hand.IsOpening = true;

            Assert.AreEqual(_options.LimitFaan, _tracker.Track(hand).Faan);
        }

        [Test]
        public void AgreesWithTheScoringOnRealHands()
        {
            var rules = HongKongRules.Create(_options);
            var players = Enumerable.Range(0, HongKongRules.SeatCount)
                .Select(seat => new AiPlayer(new HongKongStrategy(_options), AiProfiles.Casual, new SeededRandom((ulong)seat)))
                .ToArray();
            var wins = 0;

            for (var hand = 1; hand <= 50; hand++)
            {
                var setup = new HandSetup(hand % HongKongRules.SeatCount, (Wind)(hand % 4 + 1));
                var engine = new HandEngine(rules, setup, new SeededRandom((ulong)hand));
                var won = new List<HandWonEvent>();
                engine.Subscribe(0, gameEvent => { if (gameEvent is HandWonEvent win) won.Add(win); });
                engine.Start();

                var before = new HandProgress[HongKongRules.SeatCount];
                while (!engine.IsFinished)
                {
                    for (var seat = 0; seat < before.Length; seat++) before[seat] = _tracker.Track(FromView(engine.GetView(seat), setup));
                    var next = engine.PendingSeats[0];
                    engine.Submit(players[next].Decide(engine.GetView(next), engine.LegalActions(next)));
                }

                foreach (var win in won)
                {
                    wins++;
                    AssertNothingScoredWasRuledOut(before[win.Seat], win);
                    AssertFinishedHandMatches(engine, setup, win);
                }
            }

            Assert.Greater(wins, 25);
        }

        private static void AssertNothingScoredWasRuledOut(HandProgress before, HandWonEvent win)
        {
            var ruledOut = before.Patterns.Where(pattern => pattern.Status == PatternStatus.Impossible).Select(pattern => pattern.Id);
            var scored = win.Score.Awarded.Select(pattern => pattern.Id).Concat(win.Score.Skipped.Select(pattern => pattern.Id));
            CollectionAssert.IsEmpty(ruledOut.Intersect(scored));
        }

        private void AssertFinishedHandMatches(HandEngine engine, HandSetup setup, HandWonEvent win)
        {
            var hand = FromView(engine.GetView(win.Seat), setup);
            hand.Concealed = win.Hand.Where(tile => tile != win.WinningTile).Append(win.WinningTile).Select(tile => tile.Kind).ToArray();
            hand.Drawn = win.Hand.Contains(win.WinningTile) ? win.WinningTile.Kind : (TileKind?)null;

            var progress = _tracker.Track(hand);
            var scored = win.Score.Awarded.Where(pattern => !DependsOnTheWin.Contains(pattern.Id)).ToDictionary(pattern => pattern.Id, pattern => pattern.Value);
            var held = progress.Patterns.Where(pattern => pattern.Status == PatternStatus.Have && pattern.Faan > 0 && !DependsOnTheWin.Contains(pattern.Id)).ToDictionary(pattern => pattern.Id, pattern => pattern.Faan);

            Assert.IsTrue(progress.IsComplete);
            CollectionAssert.AreEquivalent(scored, held);
        }

        private static TrackedHand FromView(SeatView view, HandSetup setup)
        {
            var me = view.Players[view.Seat];
            var others = view.Players.Where((_, seat) => seat != view.Seat).ToArray();
            return new TrackedHand
            {
                Concealed = view.Hand.Select(tile => tile.Kind).ToArray(),
                Melds = me.Melds,
                Bonus = me.Bonus.Select(tile => tile.Kind).ToArray(),
                OthersBonus = others.SelectMany(player => player.Bonus).Select(tile => tile.Kind).ToArray(),
                Gone = view.Players.SelectMany(player => player.Discards).Where(tile => tile != view.Offered)
                    .Concat(others.SelectMany(player => player.Melds).Where(meld => meld.Kind.HasValue).SelectMany(meld => meld.Tiles))
                    .Select(tile => tile.Kind).ToArray(),
                SeatWind = me.SeatWind,
                RoundWind = view.RoundWind,
                IsDealer = view.Seat == setup.DealerSeat,
                IsOpening = view.Players.All(player => player.Melds.Count == 0)
                    && view.Players.Sum(player => player.Discards.Count) <= (view.Offered.HasValue ? 1 : 0)
            };
        }

        private static readonly TileKind South = new TileKind(TileCategory.Wind, (int)Wind.South);

        private PatternProgress Find(TrackedHand hand, string id) => _tracker.Track(hand).Patterns.Single(pattern => pattern.Id == id);

        // Tries every four sets and a pair from one suit and the honors.
        private static int FewestTilesForMixedOneSuit(TrackedHand hand)
        {
            var held = TileCounts.From(hand.Concealed);
            var seen = TileCounts.From(hand.Concealed.Concat(hand.Gone));
            var honors = Enumerable.Range(TileCounts.FirstHonor, TileCounts.HonorCount).ToArray();
            var best = int.MaxValue;
            for (var suit = 0; suit < TileCounts.SuitCount; suit++)
            {
                var first = suit * TileCounts.RanksPerSuit;
                var suited = Enumerable.Range(first, TileCounts.RanksPerSuit).ToArray();
                var sets = suited.Concat(honors).Select(kind => new[] { kind, kind, kind })
                    .Concat(suited.Take(7).Select(kind => new[] { kind, kind + 1, kind + 2 })).ToArray();
                foreach (var pair in suited.Concat(honors)) Extend(new int[TileCounts.KindCount], new[] { pair, pair }, 0, 4);

                void Extend(int[] used, int[] added, int from, int setsLeft)
                {
                    foreach (var kind in added) used[kind]++;
                    if (added.All(kind => used[kind] <= held[kind] + 4 - seen[kind]))
                    {
                        if (setsLeft > 0)
                        {
                            for (var next = from; next < sets.Length; next++) Extend(used, sets[next], next, setsLeft - 1);
                        }
                        else if (honors.Any(kind => used[kind] > 0) && suited.Any(kind => used[kind] > 0))
                        {
                            best = Math.Min(best, Enumerable.Range(0, used.Length).Sum(kind => Math.Max(0, used[kind] - held[kind])));
                        }
                    }

                    foreach (var kind in added) used[kind]--;
                }
            }

            return best;
        }

        private static Meld Set(string tiles)
        {
            var kinds = tiles.Split(' ').Select(Parse).ToArray();
            var type = kinds[0] == kinds[1] ? MeldType.Group : MeldType.Sequence;
            return new Meld(type, kinds[0], kinds.Select((kind, index) => new Tile(300 + index, kind)).ToArray(), true, 1);
        }

        private static Meld[] Pung(TileCategory category, int rank)
        {
            var kind = new TileKind(category, rank);
            return new[] { new Meld(MeldType.Group, kind, Enumerable.Range(200 + rank * 10, 3).Select(id => new Tile(id, kind)).ToArray(), true, 1) };
        }

        private static TrackedHand Hand(string tiles, Meld[] melds = null) => new TrackedHand
        {
            Concealed = tiles.Split(' ').Select(Parse).ToArray(),
            Melds = melds ?? Array.Empty<Meld>(),
            Bonus = Array.Empty<TileKind>(),
            OthersBonus = Array.Empty<TileKind>(),
            Gone = Array.Empty<TileKind>(),
            SeatWind = Wind.South,
            RoundWind = Wind.East
        };

        private static TileKind Parse(string code)
        {
            if (code.Length == 2) return new TileKind((TileCategory)"dbc".IndexOf(code[1]), code[0] - '0');
            var wind = "ESWN".IndexOf(code[0]);
            return wind >= 0 ? new TileKind(TileCategory.Wind, wind + 1) : new TileKind(TileCategory.Dragon, "RGP".IndexOf(code[0]) + 1);
        }
    }
}

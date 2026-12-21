using System.Linq;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class ProbeRuleSetTests
    {
        private const int PassedTiles = 3;

        private static readonly string[] Hands =
        {
            "123c 1d 2468b 13579b ESW",
            "456c 2d 2468b 13579b ESW",
            "789c 11d JJ 3d 2468b ESWN",
            "123c 5d 2468b 13579b ESW"
        };

        [Test]
        public void AllSeatsPassTilesAtTheSameTime()
        {
            var engine = Deal();
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, engine.PendingSeats);

            var passed = engine.GetView(0).Hand.Take(PassedTiles).ToArray();
            PassFirstTiles(engine);

            CollectionAssert.IsSubsetOf(passed, engine.GetView(1).Hand);
            Assert.IsTrue(Enumerable.Range(1, 3).All(seat => engine.GetView(seat).Hand.Count == ProbeRuleSet.HandSize));
            CollectionAssert.AreEqual(new[] { 0 }, engine.PendingSeats);
        }

        [Test]
        public void JokerCanCompleteAClaimedGroup()
        {
            var engine = PlayToOfferedDot();

            Claim(engine, 4);

            var meld = engine.GetView(0).Players[2].Melds.Single();
            Assert.AreEqual(4, meld.Tiles.Count);
            Assert.AreEqual(1, meld.Tiles.Count(tile => tile.Kind.Category == TileCategory.Joker));
            Assert.IsEmpty(engine.GetView(0).Players[0].Discards);
        }

        [Test]
        public void RuleSetCanForbidADiscard()
        {
            var engine = PlayToOfferedDot();

            Claim(engine, 4);

            Assert.IsTrue(engine.GetView(2).Hand.Any(tile => tile.Kind.Category == TileCategory.Joker));
            Assert.IsFalse(engine.LegalActions(2).OfType<DiscardAction>().Any(action => action.Tile.Kind.Category == TileCategory.Joker));
        }

        [Test]
        public void PlayContinuesAfterFirstWin()
        {
            var engine = PlayToFirstWin();

            Assert.IsFalse(engine.IsFinished);
            Assert.IsFalse(engine.GetView(0).Players[2].IsActive);
            CollectionAssert.AreEqual(new[] { 3 }, engine.PendingSeats);
        }

        [Test]
        public void FinishedSeatIsSkipped()
        {
            var engine = PlayToFirstWin();

            Discard(engine, 3, "5d");
            Discard(engine, 0, "9d");
            Discard(engine, 1, "2d");

            CollectionAssert.AreEqual(new[] { 3 }, engine.PendingSeats);
        }

        [Test]
        public void EmptyWallEndsHandAsDraw()
        {
            var set = TileSets.American();
            var engine = new HandEngine(ProbeRuleSet.Create(), new HandSetup(0, Wind.East), StackedWall.Create(set, Hands, "", includeRest: false));
            engine.Start();

            PassFirstTiles(engine);

            Assert.IsTrue(engine.IsFinished);
            Assert.IsTrue(engine.Outcome.IsDraw);
        }

        [Test]
        public void RandomProbeGamesFinishWithEveryTile()
        {
            const int games = 200;
            const int tileCount = 152;

            for (ulong seed = 1; seed <= games; seed++)
            {
                var random = new SeededRandom(seed);
                var engine = new HandEngine(ProbeRuleSet.Create(), new HandSetup(0, Wind.East), random);
                engine.Start();
                RandomPlayer.Play(engine, random, () =>
                {
                    var ids = TileAudit.AllIds(engine.State);
                    Assert.AreEqual(tileCount, ids.Count);
                    Assert.AreEqual(tileCount, ids.Distinct().Count());
                });
            }
        }

        private static HandEngine Deal()
        {
            var engine = new HandEngine(ProbeRuleSet.Create(), new HandSetup(0, Wind.East),
                StackedWall.Create(TileSets.American(), Hands, "9d 6d 7d 8d 4d"));
            engine.Start();
            return engine;
        }

        private static void PassFirstTiles(HandEngine engine)
        {
            for (var seat = 0; seat < ProbeRuleSet.SeatCount; seat++) engine.Submit(engine.LegalActions(seat)[0]);
        }

        private static HandEngine PlayToOfferedDot()
        {
            var engine = Deal();
            PassFirstTiles(engine);
            Discard(engine, 0, "1d");
            return engine;
        }

        private static HandEngine PlayToFirstWin()
        {
            var engine = PlayToOfferedDot();
            Claim(engine, 5);
            engine.Submit(new DeclareWinAction(2));
            return engine;
        }

        private static void Claim(HandEngine engine, int groupSize) =>
            engine.Submit(engine.LegalActions(2).OfType<ClaimMeldAction>().Single(claim => claim.FromHand.Count == groupSize - 1));

        private static void Discard(HandEngine engine, int seat, string tile) =>
            engine.Submit(engine.LegalActions(seat).OfType<DiscardAction>().First(action => action.Tile.Kind == TileNotation.Kind(tile)));
    }
}

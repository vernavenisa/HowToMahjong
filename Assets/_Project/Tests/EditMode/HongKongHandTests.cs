using System.Collections.Generic;
using System.Linq;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongHandTests
    {
        private const string Junk = "147d 258b 369c ESWN";
        private const string ChowsFiveDots = "146d 258b 369c ESWN";
        private const string PungsFiveDots = "155d 258b 369c ESWN";
        private const string BigHandNeedingFiveDots = "46d 123d 789d 234d 99d";
        private const string SmallHandNeedingFiveDots = "46d 123b 456c 789c 99b";
        private const string DealerBesideTwoReadyHands = "179d 258b 369c ESWN";
        private const string FourOnes = "1111d 258b 369c ESW";
        private const string JunkWithoutOnes = "479d 258b 369c ESWN";
        private const string QuietRound = "7777b";

        [Test]
        public void BonusTilesAreReplacedBeforePlay()
        {
            var game = Play(new[] { "12f 7d 258b 369c ESWN", Junk, Junk, Junk }, "9d", "3f 1d 4d");

            var view = game.Engine.GetView(0);

            Assert.AreEqual(3, view.Players[0].Bonus.Count);
            Assert.AreEqual(14, view.Hand.Count);
            Assert.IsFalse(view.Hand.Any(tile => tile.Kind.Category == TileCategory.Flower));
        }

        [Test]
        public void OnlyNextSeatMayChow()
        {
            var game = Play(new[] { Junk, ChowsFiveDots, ChowsFiveDots, Junk }, "5d");

            game.Discard(0, "5d");

            CollectionAssert.AreEqual(new[] { 1 }, game.Engine.PendingSeats);
            Assert.AreEqual(MeldType.Sequence, game.Actions<ClaimMeldAction>(1).Single().Type);
        }

        [Test]
        public void ViewShowsWhoOfferedTheTile()
        {
            var game = Play(new[] { Junk, ChowsFiveDots, ChowsFiveDots, Junk }, "5d");
            Assert.IsNull(game.Engine.GetView(1).OfferedBy);

            game.Discard(0, "5d");

            Assert.AreEqual(0, game.Engine.GetView(1).OfferedBy);
        }

        [Test]
        public void ViewShowsScoresAndSeatWinds()
        {
            var setup = new HandSetup(2, Wind.East, new[] { 5, -5, 0, 0 });
            var players = new HandEngine(HongKongRules.Create(new HongKongOptions()), setup, new SeededRandom(1)).GetView(0).Players;

            CollectionAssert.AreEqual(new[] { 5, -5, 0, 0 }, players.Select(player => player.Score));
            CollectionAssert.AreEqual(new[] { Wind.West, Wind.North, Wind.East, Wind.South }, players.Select(player => player.SeatWind));
        }

        [Test]
        public void PungBeatsChow()
        {
            var game = Play(new[] { Junk, ChowsFiveDots, PungsFiveDots, Junk }, "5d");
            game.Discard(0, "5d");

            game.Claim(1, MeldType.Sequence);
            game.Claim(2, MeldType.Group);

            Assert.IsEmpty(game.Player(1).Melds);
            Assert.AreEqual(MeldType.Group, game.Player(2).Melds.Single().Type);
            CollectionAssert.AreEqual(new[] { 2 }, game.Engine.PendingSeats);
        }

        [Test]
        public void WinBeatsPung()
        {
            var game = OfferFiveDotsAfterQuietRound(new[] { Junk, Junk, PungsFiveDots, BigHandNeedingFiveDots });

            game.Claim(2, MeldType.Group);
            game.Win(3);

            CollectionAssert.AreEqual(new[] { 3 }, game.Engine.Outcome.Winners);
            Assert.IsEmpty(game.Player(2).Melds);
        }

        [Test]
        public void HandBelowMinimumIsNotOfferedAWin()
        {
            var hands = new[] { Junk, Junk, Junk, SmallHandNeedingFiveDots };

            Assert.IsTrue(OfferFiveDotsAfterQuietRound(hands).CanWin(3));
            Assert.IsFalse(OfferFiveDotsAfterQuietRound(hands, new HongKongOptions(minimumFaan: 4)).CanWin(3));
        }

        [Test]
        public void OnlyQualifyingSeatIsOfferedAWin()
        {
            var game = OfferFiveDotsToTwoReadyHands(new HongKongOptions(minimumFaan: 4));

            Assert.IsFalse(game.CanWin(1));
            Assert.IsTrue(game.CanWin(3));
        }

        [Test]
        public void BothWinnersArePaidOnOneDiscard()
        {
            var game = OfferFiveDotsToTwoReadyHands(new HongKongOptions());

            game.Win(1);
            game.Win(3);

            CollectionAssert.AreEqual(new[] { 1, 3 }, game.Engine.Outcome.Winners);
            CollectionAssert.AreEqual(new[] { -136, 8, 0, 128 }, game.Engine.Outcome.Payments);
        }

        [Test]
        public void OnlyNextWinnerIsPaidWhenConfigured()
        {
            var game = OfferFiveDotsToTwoReadyHands(new HongKongOptions(multipleWinners: MultipleWinners.NextInTurnOnly));

            game.Win(1);
            game.Win(3);

            CollectionAssert.AreEqual(new[] { 1 }, game.Engine.Outcome.Winners);
            CollectionAssert.AreEqual(new[] { -8, 8, 0, 0 }, game.Engine.Outcome.Payments);
        }

        [Test]
        public void SharedPaymentsAreNotChargedToOtherWinners()
        {
            var game = OfferFiveDotsToTwoReadyHands(new HongKongOptions(discardPayment: DiscardPayment.SharedByAll));

            game.Win(1);
            game.Win(3);

            CollectionAssert.AreEqual(new[] { -68, 6, -34, 96 }, game.Engine.Outcome.Payments);
        }

        [Test]
        public void ClaimedMeldMustBeFollowedByDiscard()
        {
            var game = Play(new[] { Junk, Junk, PungsFiveDots, Junk }, "5d");
            game.Discard(0, "5d");

            game.Claim(2, MeldType.Group);

            Assert.AreEqual(11, game.Engine.LegalActions(2).Count);
            Assert.IsTrue(game.Engine.LegalActions(2).All(action => action is DiscardAction));
        }

        [Test]
        public void ConcealedKongDrawsFromBack()
        {
            var game = Play(new[] { FourOnes, JunkWithoutOnes, JunkWithoutOnes, JunkWithoutOnes }, "9b", "5d");

            game.Engine.Submit(new DeclareKongAction(0, TileNotation.Kind("1d")));

            var view = game.Engine.GetView(0);
            Assert.AreEqual(TileNotation.Kind("5d"), view.Drawn.Value.Kind);
            Assert.AreEqual(4, view.Players[0].Melds.Single().Tiles.Count);
            Assert.IsFalse(view.Players[0].Melds.Single().IsExposed);
            Assert.AreEqual(11, view.Hand.Count);
        }

        [Test]
        public void ConcealedKongIsFaceDownForOtherSeats()
        {
            var game = Play(new[] { JunkWithoutOnes, FourOnes, JunkWithoutOnes, JunkWithoutOnes }, "9b 9b", "5d");
            game.Discard(0, "9b");

            game.Engine.Submit(new DeclareKongAction(1, TileNotation.Kind("1d")));

            AssertFaceDown(game.Player(1).Melds.Single());
            AssertFaceDown(game.Events.OfType<MeldMadeEvent>().Single().Meld);
            Assert.AreEqual(TileNotation.Kind("1d"), game.Engine.GetView(1).Players[1].Melds.Single().Kind);
        }

        [Test]
        public void WinnerRevealsConcealedKong()
        {
            var hands = new[] { JunkWithoutOnes, "1111d 2222d 234b 88c", JunkWithoutOnes, JunkWithoutOnes };
            var game = Play(hands, "9b 3b", "4b 5b");
            game.Discard(0, "9b");
            game.Engine.Submit(new DeclareKongAction(1, TileNotation.Kind("1d")));
            game.Engine.Submit(new DeclareKongAction(1, TileNotation.Kind("2d")));

            game.Win(1);

            var melds = game.Events.OfType<HandWonEvent>().Single().Melds;
            CollectionAssert.AreEqual(TileNotation.Kinds("1d 2d"), melds.Select(meld => meld.Kind.Value));
            Assert.IsTrue(melds.All(meld => meld.Tiles.Count == 4));
        }

        [Test]
        public void ClaimedKongDrawsReplacement()
        {
            var game = Play(new[] { Junk, Junk, "555d 258b 369c ESWN", Junk }, "5d", "9b");
            game.Discard(0, "5d");

            game.Engine.Submit(game.Actions<ClaimMeldAction>(2).Single(claim => claim.FromHand.Count == 3));

            Assert.AreEqual(4, game.Player(2).Melds.Single().Tiles.Count);
            Assert.AreEqual(TileNotation.Kind("9b"), game.Engine.GetView(2).Drawn.Value.Kind);
        }

        [Test]
        public void WinOnSecondKongInARowScoresDoubleKong()
        {
            const string dealer = "1111d 2222d 234b 88c";
            var game = Play(new[] { dealer, JunkWithoutOnes, JunkWithoutOnes, JunkWithoutOnes }, "3b", "4b 5b");

            game.Engine.Submit(new DeclareKongAction(0, TileNotation.Kind("1d")));
            Assert.IsFalse(game.CanWin(0));
            game.Engine.Submit(new DeclareKongAction(0, TileNotation.Kind("2d")));
            game.Win(0);

            Assert.IsTrue(game.Awarded(HongKongPatterns.DoubleKongReplacement));
        }

        [Test]
        public void AddedKongCanBeRobbed()
        {
            var game = DeclareAddedKong();

            game.Win(3);

            var win = game.Events.OfType<HandWonEvent>().Single();
            Assert.IsTrue(win.Score.Awarded.Any(pattern => pattern.Id == HongKongPatterns.RobbingKong));
            CollectionAssert.AreEqual(new[] { 0, 0, -128, 128 }, win.Payments);
        }

        [Test]
        public void AddedKongOffersOnlyWins()
        {
            var game = DeclareAddedKong();

            CollectionAssert.AreEqual(new[] { 3 }, game.Engine.PendingSeats);
            Assert.IsEmpty(game.Actions<ClaimMeldAction>(3));
            Assert.IsTrue(game.Events.OfType<KongDeclaredEvent>().Any());
        }

        [Test]
        public void UnrobbedKongDrawsReplacement()
        {
            var game = DeclareAddedKong("9c");

            game.Engine.Submit(new PassAction(3));

            Assert.AreEqual(4, game.Player(2).Melds.Single().Tiles.Count);
            Assert.AreEqual(TileNotation.Kind("9c"), game.Engine.GetView(2).Drawn.Value.Kind);
        }

        [Test]
        public void KongIsNotOfferedOnEmptyWall()
        {
            var game = Play(new[] { FourOnes, JunkWithoutOnes, JunkWithoutOnes, JunkWithoutOnes }, "9b", includeRest: false);

            Assert.IsEmpty(game.Actions<DeclareKongAction>(0));
        }

        [Test]
        public void BonusDrawOnEmptyWallIsADraw()
        {
            var game = Play(new[] { Junk, Junk, Junk, Junk }, "1f", includeRest: false);

            Assert.IsTrue(game.Engine.IsFinished);
            Assert.IsTrue(game.Engine.Outcome.IsDraw);
        }

        [Test]
        public void LastDiscardAllowsOnlyWinningClaims()
        {
            var game = Play(new[] { Junk, Junk, PungsFiveDots, BigHandNeedingFiveDots }, QuietRound + "5d", includeRest: false);
            game.PlayQuietRound();
            game.Discard(0, "5d");

            CollectionAssert.AreEqual(new[] { 3 }, game.Engine.PendingSeats);

            game.Win(3);
            Assert.IsTrue(game.Awarded(HongKongPatterns.LastTile));
        }

        [Test]
        public void DealerWinningOnFirstDrawIsHeavenly()
        {
            const string other = "17d 9b 258b 369c ESWN";
            var game = Play(new[] { BigHandNeedingFiveDots, other, other, other }, "5d");

            game.Win(0);

            Assert.IsTrue(game.Awarded(HongKongPatterns.HeavenlyHand));
            CollectionAssert.AreEqual(new[] { 192, -64, -64, -64 }, game.Engine.Outcome.Payments);
        }

        [Test]
        public void WinOnDealersFirstDiscardIsEarthly()
        {
            var game = Play(new[] { Junk, Junk, Junk, SmallHandNeedingFiveDots }, "5d", options: new HongKongOptions(minimumFaan: 4));
            game.Discard(0, "5d");

            game.Win(3);

            Assert.IsTrue(game.Awarded(HongKongPatterns.EarthlyHand));
        }

        [Test]
        public void LaterWinsAreNotEarthly()
        {
            var game = OfferFiveDotsAfterQuietRound(new[] { Junk, Junk, Junk, SmallHandNeedingFiveDots });

            game.Win(3);

            Assert.IsFalse(game.Awarded(HongKongPatterns.EarthlyHand));
        }

        private static void AssertFaceDown(Meld meld)
        {
            Assert.AreEqual(4, meld.Size);
            Assert.IsNull(meld.Kind);
            Assert.IsEmpty(meld.Tiles);
        }

        private static Game OfferFiveDotsToTwoReadyHands(HongKongOptions options) =>
            OfferFiveDotsAfterQuietRound(
                new[] { DealerBesideTwoReadyHands, SmallHandNeedingFiveDots, Junk, BigHandNeedingFiveDots }, options);

        private static Game OfferFiveDotsAfterQuietRound(string[] hands, HongKongOptions options = null)
        {
            var game = Play(hands, QuietRound + "5d", options: options);
            game.PlayQuietRound();
            game.Discard(0, "5d");
            return game;
        }

        private static Game DeclareAddedKong(string replacement = "")
        {
            var game = Play(new[] { Junk, Junk, PungsFiveDots, BigHandNeedingFiveDots }, QuietRound + "5d 111b 5d", replacement);
            game.PlayQuietRound();
            game.Discard(0, "5d");
            game.Claim(2, MeldType.Group);
            game.Engine.Submit(new PassAction(3));
            game.Discard(2, "N");
            game.Discard(3, "1b");
            game.Discard(0, "1b");
            game.Discard(1, "1b");
            game.Engine.Submit(new DeclareKongAction(2, TileNotation.Kind("5d")));
            return game;
        }

        private static Game Play(
            string[] hands, string draws, string backDraws = "", HongKongOptions options = null, bool includeRest = true)
        {
            var rules = HongKongRules.Create(options ?? new HongKongOptions());
            return new Game(new HandEngine(rules, new HandSetup(0, Wind.East),
                StackedWall.Create(rules.TileSet, hands, draws, backDraws, includeRest)));
        }

        private sealed class Game
        {
            public HandEngine Engine { get; }
            public List<GameEvent> Events { get; } = new List<GameEvent>();

            public Game(HandEngine engine)
            {
                Engine = engine;
                Engine.Subscribe(0, Events.Add);
                Engine.Start();
            }

            public PlayerView Player(int seat) => Engine.GetView(0).Players[seat];

            public IEnumerable<T> Actions<T>(int seat) => Engine.LegalActions(seat).OfType<T>();

            public bool CanWin(int seat) => Actions<DeclareWinAction>(seat).Any();

            public bool Awarded(string pattern) =>
                Events.OfType<HandWonEvent>().Single().Score.Awarded.Any(awarded => awarded.Id == pattern);

            public void Win(int seat) => Engine.Submit(new DeclareWinAction(seat));

            public void Claim(int seat, MeldType type) =>
                Engine.Submit(Actions<ClaimMeldAction>(seat).First(claim => claim.Type == type));

            public void Discard(int seat, string tile) =>
                Engine.Submit(Actions<DiscardAction>(seat).First(action => action.Tile.Kind == TileNotation.Kind(tile)));

            public void PlayQuietRound()
            {
                for (var seat = 0; seat < 4; seat++) Discard(seat, QuietRound.Substring(QuietRound.Length - 2));
            }
        }
    }
}

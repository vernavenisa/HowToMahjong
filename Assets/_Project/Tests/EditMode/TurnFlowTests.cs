using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class TurnFlowTests
    {
        private const int HandSize = 5;

        [Test]
        public void HigherPriorityClaimBeatsEarlierSeat()
        {
            var slow = new StubClaim(2, false, 1);
            var fast = new StubClaim(1, false, 3);

            Resolve(slow, fast);

            Assert.IsEmpty(slow.Applied);
            CollectionAssert.AreEqual(new[] { 3 }, fast.Applied);
        }

        [Test]
        public void EqualClaimsGoToTheNextSeatInTurn()
        {
            var claim = new StubClaim(1, false, 1, 3);

            Resolve(claim);

            CollectionAssert.AreEqual(new[] { 3 }, claim.Applied);
        }

        [Test]
        public void SeveralClaimsAreAppliedWhenAllowed()
        {
            var claim = new StubClaim(1, true, 1, 3);

            Resolve(claim);

            CollectionAssert.AreEqual(new[] { 3, 1 }, claim.Applied);
        }

        [Test]
        public void PassingLetsPlayContinue()
        {
            var engine = DiscardFromSeatTwo(new StubClaim(1, false, 1, 3));
            Assert.IsNotNull(engine.GetView(1).Offered);

            engine.Submit(new PassAction(1));
            engine.Submit(new PassAction(3));

            CollectionAssert.AreEqual(new[] { 3 }, engine.PendingSeats);
            Assert.IsNotNull(engine.GetView(3).Drawn);
            Assert.IsNull(engine.GetView(1).Offered);
        }

        [Test]
        public void BonusDrawIsReplacedFromTheBack()
        {
            var set = TileSets.HongKong(true);
            var wall = StackedWall.Create(set, new[] { "12345d", "12345b", "12345c", "6789d E" }, "1f", "9c");
            var engine = Start(wall, 0);

            var view = engine.GetView(0);

            Assert.AreEqual(TileNotation.Kind("1f"), view.Players[0].Bonus.Single().Kind);
            Assert.AreEqual(TileNotation.Kind("9c"), view.Drawn.Value.Kind);
        }

        private static void Resolve(params StubClaim[] claims)
        {
            var engine = DiscardFromSeatTwo(claims);
            foreach (var seat in engine.PendingSeats)
            {
                engine.Submit(engine.LegalActions(seat).First(action => !(action is PassAction)));
            }
        }

        private static HandEngine DiscardFromSeatTwo(params StubClaim[] claims)
        {
            var engine = Start(Wall.Shuffled(TileSets.HongKong(false), new SeededRandom(1)), 2, claims);
            engine.Submit(engine.LegalActions(2)[0]);
            return engine;
        }

        private static HandEngine Start(Wall wall, int dealer, params StubClaim[] claims)
        {
            var flow = new TurnFlow(new ITurnActionRule[0], claims, new EndImmediately(), kind => kind.Category == TileCategory.Flower);
            var rules = new RuleSet("stub", 4, TileSets.HongKong(true),
                () => new DealPhase(HandSize, state => flow.Draw(state.DealerSeat, DrawSource.Front)));
            var engine = new HandEngine(rules, new HandSetup(dealer, Wind.East), wall);
            engine.Start();
            return engine;
        }

        private sealed class StubAction : PlayerAction
        {
            public StubClaim Owner { get; }

            public StubAction(int seat, StubClaim owner) : base(seat)
            {
                Owner = owner;
            }
        }

        private sealed class StubClaim : IClaimRule
        {
            private readonly int[] _seats;

            public int Priority { get; }
            public bool AllowsSeveral { get; }
            public List<int> Applied { get; } = new List<int>();

            public StubClaim(int priority, bool allowsSeveral, params int[] seats)
            {
                Priority = priority;
                AllowsSeveral = allowsSeveral;
                _seats = seats;
            }

            public IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer)
            {
                if (_seats.Contains(seat)) yield return new StubAction(seat, this);
            }

            public bool Handles(PlayerAction action) => action is StubAction stub && stub.Owner == this;

            public IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow)
            {
                Applied.AddRange(claims.Select(claim => claim.Seat));
                return null;
            }
        }

        private sealed class EndImmediately : IHandEndRule
        {
            public IPhase AfterWin(HandState state, int lastSeat, TurnFlow flow) => null;
            public IPhase AfterExhaustion(HandState state) => null;
        }
    }
}

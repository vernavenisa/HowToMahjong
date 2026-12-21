using System.Collections.Generic;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class AiPlayerTests
    {
        private const int Seat = 1;
        private const int Trials = 200;

        private static readonly AiProfile AlwaysSlips = new AiProfile(
            countsVisibleTiles: true, minimumAwareness: 1, slipChance: 1, slipTolerance: 1, claimEagerness: 1,
            planLoyalty: 0, valueWeight: 0, defenceThreshold: 1, defenceWeight: 0, scoreCaution: 0);

        [Test]
        public void SlipIsNeverTheBestOrWorstDiscard()
        {
            var actions = Enumerable.Range(0, 6).Select(id => Scored(id, 10 - id)).ToArray();
            var chosen = Choices(new StubStrategy(actions));

            CollectionAssert.DoesNotContain(chosen, actions[0].Action);
            CollectionAssert.DoesNotContain(chosen, actions[5].Action);
            Assert.Greater(chosen.Distinct().Count(), 1);
        }

        [Test]
        public void SlipNeverBreaksAFinishedSet()
        {
            var actions = new[] { Scored(0, 10), Scored(1, 9, true), Scored(2, 8), Scored(3, 7), Scored(4, 6) };

            CollectionAssert.DoesNotContain(Choices(new StubStrategy(actions)), actions[1].Action);
        }

        [Test]
        public void SlipStaysWithinTolerance()
        {
            var profile = new AiProfile(true, 1, 1, 0.2, 1, 0, 0, 1, 0, 0);
            var actions = new[] { Scored(0, 10), Scored(1, 9), Scored(2, 5), Scored(3, 4), Scored(4, 3), Scored(5, 2) };

            Assert.IsTrue(Choices(new StubStrategy(actions), profile).All(action => action.Equals(actions[1].Action)));
        }

        [Test]
        public void NeverSlipsOnAWin()
        {
            var win = new ScoredAction(new DeclareWinAction(Seat), 100);
            var strategy = new StubStrategy(new[] { win, Scored(1, 9), Scored(2, 8), Scored(3, 7) });

            Assert.IsTrue(Choices(strategy).All(action => action is DeclareWinAction));
        }

        [Test]
        public void WithoutSlipsPlaysTheTopAction()
        {
            var actions = new[] { Scored(0, 10), Scored(1, 9), Scored(2, 8) };

            Assert.IsTrue(Choices(new StubStrategy(actions), AiProfiles.Experienced).All(action => action.Equals(actions[0].Action)));
        }

        [Test]
        public void AdviceNeverSlips()
        {
            var actions = new[] { Scored(0, 10), Scored(1, 9), Scored(2, 8), Scored(3, 7) };
            var player = new AiPlayer(new StubStrategy(actions), AlwaysSlips, new SeededRandom(1));

            Assert.AreSame(actions[0], player.Rank(View(60), new PlayerAction[0])[0]);
        }

        [Test]
        public void MemoryResetsWhenANewHandStarts()
        {
            var strategy = new StubStrategy(new[] { Scored(0, 10, false, "plan-a") });
            var player = new AiPlayer(strategy, AiProfiles.Experienced, new SeededRandom(1));

            player.Decide(View(60), new PlayerAction[0]);
            player.Decide(View(56), new PlayerAction[0]);
            Assert.AreEqual("plan-a", strategy.PlansSeen.Last());

            player.Decide(View(80), new PlayerAction[0]);
            Assert.IsNull(strategy.PlansSeen.Last());
        }

        [Test]
        public void SameSeedPlaysTheSameHand() => CollectionAssert.AreEqual(PlayTranscript(4), PlayTranscript(4));

        [Test]
        public void EveryDifficultyFinishesHandsLegally([Values(0, 1, 2)] int level) => PlayHands(20, Profiles[level], new HongKongOptions());

        [Test]
        public void HouseRulesPlayLegally()
        {
            PlayHands(5, AiProfiles.Experienced, new HongKongOptions(minimumFaan: 0));
            PlayHands(5, AiProfiles.Casual, new HongKongOptions(useBonusTiles: false));
            PlayHands(5, AiProfiles.Experienced, new HongKongOptions(allowSevenPairs: true));
            PlayHands(5, AiProfiles.Beginner, new HongKongOptions(minimumFaan: 10));
        }

        private static readonly AiProfile[] Profiles = { AiProfiles.Beginner, AiProfiles.Casual, AiProfiles.Experienced };

        private static void PlayHands(int hands, AiProfile profile, HongKongOptions options)
        {
            var players = CreatePlayers(profile, options);
            for (ulong seed = 1; seed <= (ulong)hands; seed++) Play(seed, players, options);
        }

        private static List<string> PlayTranscript(ulong seed)
        {
            var options = new HongKongOptions();
            var engine = CreateEngine(seed, options);
            var discards = new List<string>();
            engine.Subscribe(0, gameEvent =>
            {
                if (gameEvent is TileDiscardedEvent discard) discards.Add($"{discard.Seat} {discard.Tile}");
            });
            engine.Start();
            HandRunner.PlayToEnd(engine, CreatePlayers(AiProfiles.Beginner, options));
            return discards;
        }

        private static void Play(ulong seed, IReadOnlyList<IPlayerAgent> players, HongKongOptions options)
        {
            var engine = CreateEngine(seed, options);
            engine.Start();
            HandRunner.PlayToEnd(engine, players);
            Assert.IsTrue(engine.IsFinished);
        }

        private static HandEngine CreateEngine(ulong seed, HongKongOptions options) =>
            new HandEngine(HongKongRules.Create(options), new HandSetup(0, Wind.East), new SeededRandom(seed));

        private static IReadOnlyList<IPlayerAgent> CreatePlayers(AiProfile profile, HongKongOptions options) =>
            Enumerable.Range(0, HongKongRules.SeatCount)
                .Select(seat => new AiPlayer(new HongKongStrategy(options), profile, new SeededRandom((ulong)seat)))
                .ToArray();

        private static List<PlayerAction> Choices(StubStrategy strategy, AiProfile profile = null)
        {
            var player = new AiPlayer(strategy, profile ?? AlwaysSlips, new SeededRandom(1));
            return Enumerable.Range(0, Trials).Select(_ => player.Decide(View(60), new PlayerAction[0])).ToList();
        }

        private static SeatView View(int wall) => new TestTable(wall).View(Seat);

        private static ScoredAction Scored(int id, double score, bool breaksSet = false, string plan = null) =>
            new ScoredAction(new DiscardAction(Seat, new Tile(id, new TileKind(TileCategory.Dots, id + 1))), score, null, plan, breaksSet);

        private sealed class StubStrategy : IHandStrategy
        {
            private readonly IReadOnlyList<ScoredAction> _actions;

            public List<string> PlansSeen { get; } = new List<string>();

            public StubStrategy(IReadOnlyList<ScoredAction> actions)
            {
                _actions = actions;
            }

            public IReadOnlyList<ScoredAction> Rank(
                SeatView view, IReadOnlyList<PlayerAction> legalActions, AiProfile profile, HandMemory memory)
            {
                PlansSeen.Add(memory.CommittedPlan);
                return _actions;
            }
        }
    }
}

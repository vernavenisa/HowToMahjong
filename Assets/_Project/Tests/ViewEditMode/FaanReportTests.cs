using System.Collections.Generic;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class FaanReportTests
    {
        private const int Dealer = 1;

        private static readonly HongKongOptions Options = new HongKongOptions();
        private static readonly PatternGuide Guide = new PatternGuide(HongKongPatternText.Entries);

        [Test]
        public void GroupsFaanByStatus()
        {
            var report = Report(
                Pattern(HongKongPatterns.DragonSet, PatternStatus.Have, 2),
                Pattern(HongKongPatterns.MixedOneSuit, PatternStatus.Close, 3, PatternNote.TilesNeeded, 2),
                Pattern(HongKongPatterns.AllSequences, PatternStatus.Impossible, 1, PatternNote.HasPung));

            var have = report.RowsFor(PatternStatus.Have, false).Single();
            var close = report.RowsFor(PatternStatus.Close, false).Single();
            var lost = report.RowsFor(PatternStatus.Impossible, false).Single();
            Assert.AreEqual(("Dragon pung", "2", ""), (have.Name, have.Worth, have.Note));
            Assert.AreEqual(("Mixed one suit", "+3", "Need 2 more tiles to win with it"), (close.Name, close.Worth, close.Note));
            Assert.AreEqual(("All chows", "", "You have a pung or kong on the table"), (lost.Name, lost.Worth, lost.Note));
        }

        [Test]
        public void NamesTheTilesStillNeeded()
        {
            var dragon = new TileKind(TileCategory.Dragon, 2);

            Assert.AreEqual("Need 2 more green dragons", FaanText.NoteOn(new PatternProgress(HongKongPatterns.DragonSet, PatternStatus.Possible, PatternNote.KindNeeded, 1, 2, dragon)));
            Assert.AreEqual("Need 1 more green dragon", FaanText.NoteOn(new PatternProgress(HongKongPatterns.DragonSet, PatternStatus.Close, PatternNote.KindNeeded, 1, 1, dragon)));
        }

        [Test]
        public void RareHandsAreFoldedAwayUntilClose()
        {
            var far = Report(Pattern(HongKongPatterns.NineGates, PatternStatus.Possible, 10));
            var close = Report(Pattern(HongKongPatterns.NineGates, PatternStatus.Close, 10));

            Assert.IsEmpty(far.RowsFor(PatternStatus.Possible, false));
            Assert.AreEqual(1, far.RowsFor(PatternStatus.Possible, true).Count);
            Assert.AreEqual(1, close.RowsFor(PatternStatus.Close, false).Count);
        }

        [Test]
        public void AnnouncesOnlyNewFaan()
        {
            var before = Report(Pattern(HongKongPatterns.DragonSet, PatternStatus.Have, 1), Pattern(HongKongPatterns.OwnFlower, PatternStatus.Possible, 1));
            var after = Report(Pattern(HongKongPatterns.DragonSet, PatternStatus.Have, 2), Pattern(HongKongPatterns.OwnFlower, PatternStatus.Have, 1));

            CollectionAssert.AreEquivalent(new[] { ("Dragon pung", 1), ("Own flower", 1) }, after.EarnedSince(before));
            Assert.IsEmpty(after.EarnedSince(after));
        }

        [Test]
        public void ExplainsAFaanInThisHand()
        {
            var entry = Report(Pattern(HongKongPatterns.AllSequences, PatternStatus.Impossible, 1, PatternNote.HasPung)).Explain(HongKongPatterns.AllSequences);

            Assert.AreEqual("All chows", entry.Title);
            Assert.AreEqual("Every set is a chow.\nWorth 1 faan.\nYou can't get it this hand: you have a pung or kong on the table.", entry.Meaning);
            Assert.IsNotEmpty(TileNotation.Parse(entry.Example));
        }

        [Test]
        public void SaysWhenACompleteHandIsTooSmall()
        {
            var report = new FaanReport(new HandProgress(new PatternProgress[0], 2, true), Guide, Options);

            Assert.IsTrue(report.IsCompleteButShort);
        }

        [Test]
        public void ANewHandStartsWithNothingOnIt()
        {
            var report = new FaanCoach(Options, Guide, 2).NewHand();

            Assert.AreEqual(0, report.Faan);
            Assert.IsFalse(report.IsCompleteButShort);
            foreach (PatternStatus status in System.Enum.GetValues(typeof(PatternStatus))) Assert.IsEmpty(report.RowsFor(status, true));
        }

        [Test]
        public void EveryExampleCanBeShown()
        {
            foreach (var entry in HongKongPatternText.Entries)
            {
                var kinds = TileNotation.Parse(entry.Example).SelectMany(group => group).ToArray();
                Assert.DoesNotThrow(() => kinds.Select(TileFaces.IndexOf).ToArray(), entry.Id);
                Assert.LessOrEqual(kinds.GroupBy(kind => kind).Select(copies => copies.Count()).DefaultIfEmpty().Max(), 4, entry.Id);
            }
        }

        [Test]
        public void WholeHandExamplesScoreTheirPattern()
        {
            var evaluator = new HongKongHandEvaluator(true);
            foreach (var entry in HongKongPatternText.Entries)
            {
                var kinds = TileNotation.Parse(entry.Example).SelectMany(group => group).ToArray();
                if (kinds.Length != 14) continue;

                var context = new HongKongWinContext(Wind.South, Wind.East, kinds.Last(), new TileKind[0], isSelfDraw: true);
                var score = new HongKongScorer(Options.LimitFaan).Score(evaluator.GetReadings(kinds, new Meld[0]), context);
                var matched = score.Awarded.Select(pattern => pattern.Id).Concat(score.Skipped.Select(pattern => pattern.Id));
                CollectionAssert.Contains(matched, entry.Id);
            }
        }

        [Test]
        public void FollowsEveryStepOfRealHands()
        {
            var coach = new FaanCoach(Options, Guide, 2);
            var queue = new Queue<GameEvent>();
            var reports = 0;
            foreach (var engine in TestHands.Play(20, hand => { queue.Clear(); hand.Subscribe(0, queue.Enqueue); }, _ => { }))
            {
                var state = new TableState(0, HongKongRules.SeatCount, 144);
                while (queue.Count > 0)
                {
                    var gameEvent = queue.Dequeue();
                    if (gameEvent is HandWonEvent) break;

                    state.Apply(gameEvent);
                    var report = coach.Report(state, Dealer, Wind.East);
                    foreach (var status in new[] { PatternStatus.Have, PatternStatus.Close, PatternStatus.Possible, PatternStatus.Impossible })
                    {
                        foreach (var row in report.RowsFor(status, true)) Assert.IsNotEmpty(report.Explain(row.Id).Meaning);
                    }

                    reports++;
                }
            }

            Assert.Greater(reports, 1000);
        }

        private static PatternProgress Pattern(string id, PatternStatus status, int faan, PatternNote note = PatternNote.None, int needed = 0) =>
            new PatternProgress(id, status, note, faan, needed);

        private static FaanReport Report(params PatternProgress[] patterns) =>
            new FaanReport(new HandProgress(patterns, patterns.Where(pattern => pattern.Status == PatternStatus.Have).Sum(pattern => pattern.Faan), false), Guide, Options);
    }
}

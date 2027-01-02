using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class LessonTests
    {
        private static IEnumerable<Lesson> Lessons => CourseText.Parts.SelectMany(part => part.Lessons);

        [Test]
        public void EveryLessonHasItsOwnIdAndTitle()
        {
            CollectionAssert.AllItemsAreUnique(Lessons.Select(lesson => lesson.Id));
            CollectionAssert.AllItemsAreUnique(Lessons.Select(lesson => lesson.Title));
            Assert.AreEqual(4, CourseText.Parts.Count);
        }

        [Test]
        public void EveryStepCanBeFinished()
        {
            foreach (var lesson in Lessons.Where(lesson => lesson.IsReady))
            {
                var session = new LessonSession(lesson);
                do
                {
                    Assert.IsNotEmpty(session.Step.Text);
                    foreach (var kind in session.Tiles) Assert.DoesNotThrow(() => TileFaces.IndexOf(kind));

                    if (session.Step.Activity == LessonActivity.TapHand) session.TapHand();
                    for (var tile = 0; tile < session.Tiles.Count; tile++) session.Tap(tile);
                    Assert.IsTrue(session.IsStepDone, session.Step.Text);
                }
                while (session.Advance());
            }
        }

        [Test]
        public void StepsThatAskForSomethingWaitForIt()
        {
            foreach (var step in Lessons.SelectMany(lesson => lesson.Steps))
            {
                Assert.AreEqual(step.Activity == LessonActivity.Read, step.Prompt.Length == 0, step.Text);
                if (step.Activity == LessonActivity.TapTiles) Assert.IsNotEmpty(step.Wanted, step.Text);
            }
        }

        [Test]
        public void AWrongTapNamesTheTileAndKeepsWaiting()
        {
            var session = Session(Tap("2d 5d", "5d"));

            Assert.AreEqual(LessonTap.Wrong, session.Tap(0));
            StringAssert.Contains("2 of dots", session.Message);
            Assert.IsFalse(session.IsStepDone);
            Assert.AreEqual(LessonTap.Right, session.Tap(1));
            Assert.IsTrue(session.IsStepDone);
            Assert.AreEqual("Well done.", session.Message);
        }

        [Test]
        public void EveryWantedTileMustBeFoundOnce()
        {
            var session = Session(Tap("1b E 3b", "1b 3b"));

            session.Tap(0);
            Assert.AreEqual(LessonTap.Ignored, session.Tap(0));
            Assert.IsFalse(session.IsStepDone);
            StringAssert.Contains("1 of 2", session.Message);
            session.Tap(2);
            Assert.IsTrue(session.IsStepDone);
            Assert.AreEqual(LessonTap.Ignored, session.Tap(1));
        }

        [Test]
        public void TheInstructionStaysUntilTheStepIsDone()
        {
            var session = Session(Tap("1b 2d 3b", "1b 3b"));
            Assert.AreEqual("Tap it.", session.Message);

            session.Tap(1);
            Assert.AreEqual("That's the 2 of dots. Tap it.", session.Message);
            session.Tap(0);
            Assert.AreEqual("Found 1 of 2. Tap it.", session.Message);
            session.Tap(2);
            Assert.AreEqual("Well done.", session.Message);
        }

        [Test]
        public void TheLatestDiscardIsThePlayersOwn()
        {
            var state = LessonTables.For(LessonTable.Discards);

            Assert.AreEqual(state.LatestDiscard, state.Players[state.Viewer].Discards.Last());
        }

        [Test]
        public void CanGoBackAndForward()
        {
            var session = Session(Tap("5d", "5d"), LessonStep.Read("Second"));

            Assert.IsFalse(session.CanGoBack);
            Assert.IsFalse(session.Advance());
            session.Tap(0);
            Assert.IsTrue(session.Advance());
            Assert.AreEqual(2, session.StepNumber);
            session.GoBack();
            Assert.AreEqual(1, session.StepNumber);
            Assert.IsFalse(session.IsStepDone);
        }

        [Test]
        public void KnowsWhenTheLessonIsOver()
        {
            var session = Session(LessonStep.Read("Only"));

            Assert.IsTrue(session.IsLastStep);
            Assert.IsFalse(session.Advance());
        }

        [Test]
        public void RemembersFinishedLessons()
        {
            var store = new MemoryStore();
            new LessonProgress(store).MarkDone("tiles");

            Assert.IsTrue(new LessonProgress(store).IsDone("tiles"));
            Assert.IsFalse(new LessonProgress(store).IsDone("deal"));
            Assert.IsTrue(store.IsSaved);
        }

        [TestCase(LessonTable.Hands, 13, 0)]
        [TestCase(LessonTable.Discards, 13, 2)]
        [TestCase(LessonTable.Finished, 14, 0)]
        public void LessonTablesLookLikeARealGame(LessonTable table, int handSize, int discardsEach)
        {
            var state = LessonTables.For(table);

            Assert.AreEqual(handSize, state.Players[state.Viewer].KnownHand.Count);
            foreach (var player in state.Players)
            {
                Assert.AreEqual(discardsEach, player.Discards.Count);
                if (player != state.Players[state.Viewer]) Assert.AreEqual((13, 0), (player.HandCount, player.KnownHand.Count));
            }

            var seen = state.Players.SelectMany(player => player.KnownHand.Concat(player.Discards)).ToArray();
            CollectionAssert.AllItemsAreUnique(seen.Select(tile => tile.Id));
            Assert.LessOrEqual(seen.GroupBy(tile => tile.Kind).Max(copies => copies.Count()), 4);
        }

        [Test]
        public void FinishedHandIsFourSetsAndAPair()
        {
            var state = LessonTables.For(LessonTable.Finished);
            var kinds = state.Players[state.Viewer].KnownHand.Select(tile => tile.Kind).ToArray();

            Assert.IsNotEmpty(new Mahjong.Model.HongKong.HongKongHandEvaluator(false).GetReadings(kinds, new Meld[0]));
        }

        private static LessonStep Tap(string tiles, string wanted) => LessonStep.TapTiles("Look.", "Tap it.", tiles, wanted, "Well done.");

        private static LessonSession Session(params LessonStep[] steps) => new LessonSession(new Lesson("test", "Test", steps));
    }
}

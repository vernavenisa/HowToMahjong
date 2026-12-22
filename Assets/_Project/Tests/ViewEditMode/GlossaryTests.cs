using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class GlossaryTests
    {
        private const string Color = "#FFCC00";

        private static readonly Glossary Terms = new Glossary(new[]
        {
            new GlossaryEntry("pung", "Pung", "Three matching tiles.", "555d", "pung", "pungs"),
            new GlossaryEntry("self-draw", "Self-draw", "Drew it yourself.", "", "self-draw")
        });

        [TestCase("Call pung now", "Call <link=\"pung\"><color=#FFCC00><u>pung</u></color></link> now")]
        [TestCase("All pungs", "All <link=\"pung\"><color=#FFCC00><u>pungs</u></color></link>")]
        [TestCase("Self-draw", "<link=\"self-draw\"><color=#FFCC00><u>Self-draw</u></color></link>")]
        [TestCase("pungent", "pungent")]
        [TestCase("<b=pung>x</b>", "<b=pung>x</b>")]
        [TestCase("", "")]
        public void MarksKnownWords(string text, string expected) => Assert.AreEqual(expected, Terms.Mark(text, Color));

        [Test]
        public void MarksOnlyTheFirstUse() => Assert.AreEqual(1, CountLinks(Terms.Mark("A pung, two pungs, another pung", Color)));

        [Test]
        public void CanLeaveOutTheTermBeingExplained() => Assert.AreEqual("A pung", Terms.Mark("A pung", Color, "pung"));

        [Test]
        public void EveryTermIsExplained()
        {
            CollectionAssert.AllItemsAreUnique(GlossaryText.Entries.Select(entry => entry.Id));
            CollectionAssert.AllItemsAreUnique(GlossaryText.Entries.SelectMany(entry => entry.Words));
            foreach (var entry in GlossaryText.Entries)
            {
                Assert.IsNotEmpty(entry.Title);
                Assert.IsNotEmpty(entry.Meaning);
                Assert.IsNotEmpty(entry.Words);
                foreach (var kind in TileNotation.Parse(entry.Example).SelectMany(group => group)) Assert.DoesNotThrow(() => TileFaces.IndexOf(kind));
            }
        }

        [Test]
        public void EveryCallCanBeLookedUp()
        {
            var glossary = new Glossary(GlossaryText.Entries);
            foreach (var word in new[] { GameText.Win, GameText.Kong, GameText.Pung, GameText.Chow, GameText.Pair, GameText.Flowers, GameText.Dealer, "faan" })
            {
                Assert.AreEqual(1, CountLinks(glossary.Mark(word, Color)), word);
            }
        }

        [Test]
        public void ReadsTileNotation()
        {
            var groups = TileNotation.Parse("23d EE 4s");

            Assert.AreEqual(3, groups.Count);
            CollectionAssert.AreEqual(new[] { new TileKind(TileCategory.Dots, 2), new TileKind(TileCategory.Dots, 3) }, groups[0]);
            CollectionAssert.AreEqual(new[] { new TileKind(TileCategory.Wind, 1), new TileKind(TileCategory.Wind, 1) }, groups[1]);
            Assert.AreEqual(new TileKind(TileCategory.Season, 4), groups[2].Single());
        }

        private static int CountLinks(string text) => text.Split(new[] { "<link" }, System.StringSplitOptions.None).Length - 1;
    }
}

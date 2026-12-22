using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class ActionChoicesTests
    {
        [Test]
        public void NamesEachKindOfCallOnce()
        {
            var tiles = Enumerable.Range(0, 3).Select(id => new Tile(id, new TileKind(TileCategory.Dots, 5))).ToArray();
            var actions = new PlayerAction[]
            {
                new PassAction(0),
                new ClaimMeldAction(0, MeldType.Group, tiles),
                new ClaimMeldAction(0, MeldType.Group, tiles.Take(2).ToArray()),
                new ClaimMeldAction(0, MeldType.Sequence, tiles.Take(2).ToArray()),
                new ClaimMeldAction(0, MeldType.Sequence, tiles.Skip(1).ToArray())
            };

            CollectionAssert.AreEqual(new[] { GameText.Kong, GameText.Pung, GameText.Chow }, ActionChoices.CallsIn(actions));
        }

        private static readonly Tile FiveDots = Tile(1, 5);

        [Test]
        public void ChoicesRunFromBestToPass()
        {
            var choices = ActionChoices.For(new PlayerAction[]
            {
                new ClaimMeldAction(0, MeldType.Group, new[] { Tile(2, 5), Tile(3, 5) }),
                new ClaimMeldAction(0, MeldType.Group, new[] { Tile(2, 5), Tile(3, 5), Tile(4, 5) }),
                new ClaimMeldAction(0, MeldType.Sequence, new[] { Tile(6, 3), Tile(7, 4) }),
                new PassAction(0),
                new DeclareWinAction(0)
            }, FiveDots);

            CollectionAssert.AreEqual(new[] { "Mahjong", "Kong", "Pung", "Chow", "Pass" }, choices.Select(choice => choice.Label));
        }

        [Test]
        public void SeveralChowsAreNamedByTheirTiles()
        {
            var choices = ActionChoices.For(new PlayerAction[]
            {
                new ClaimMeldAction(0, MeldType.Sequence, new[] { Tile(6, 3), Tile(7, 4) }),
                new ClaimMeldAction(0, MeldType.Sequence, new[] { Tile(7, 4), Tile(8, 6) }),
                new PassAction(0)
            }, FiveDots);

            CollectionAssert.AreEqual(new[] { "Chow 3-4-5", "Chow 4-5-6", "Pass" }, choices.Select(choice => choice.Label));
        }

        [Test]
        public void SeveralKongsAreNamedByTheirTile()
        {
            var choices = ActionChoices.For(new PlayerAction[]
            {
                new DeclareKongAction(0, new TileKind(TileCategory.Dots, 5)),
                new DeclareKongAction(0, new TileKind(TileCategory.Dragon, 1))
            }, null);

            CollectionAssert.AreEqual(new[] { "Kong 5 of dots", "Kong red dragon" }, choices.Select(choice => choice.Label));
        }

        [Test]
        public void DiscardsAreNotButtons() =>
            Assert.IsEmpty(ActionChoices.For(new PlayerAction[] { new DiscardAction(0, FiveDots) }, null));

        private static Tile Tile(int id, int rank) => new Tile(id, new TileKind(TileCategory.Dots, rank));
    }
}

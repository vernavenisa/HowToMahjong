using System.Linq;
using Mahjong.Model;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class EventTimingsTests
    {
        private static readonly EventTimings Timings = new EventTimings();
        private static readonly TileKind FiveDots = new TileKind(TileCategory.Dots, 5);

        [Test]
        public void CallsTakeMuchLongerThanDiscards([Values(3, 4)] int size)
        {
            var discard = Timings.For(new TileDiscardedEvent(1, new Tile(1, FiveDots)), false);

            Assert.Greater(Timings.For(Claimed(MeldType.Group, size), false).Total, discard.Total * 2);
            Assert.Greater(Timings.For(Claimed(MeldType.Sequence, 3), false).Total, discard.Total * 2);
        }

        [Test]
        public void CallIsAnnouncedBeforeTilesMoveAndHeldAfter()
        {
            var beats = Timings.For(Claimed(MeldType.Group, 3), false);

            Assert.Greater(beats.Announce, 0);
            Assert.Greater(beats.Move, 0);
            Assert.Greater(beats.Hold, 0);
        }

        [Test]
        public void YourOwnCallsAreShorter() =>
            Assert.Less(Timings.For(Claimed(MeldType.Group, 3), true).Total, Timings.For(Claimed(MeldType.Group, 3), false).Total);

        [Test]
        public void AddedKongIsAnnouncedOnlyOnce()
        {
            var pung = Claimed(MeldType.Group, 3).Meld;
            var kong = Claimed(MeldType.Group, 4).Meld;

            Assert.Greater(Timings.For(new KongDeclaredEvent(1, new Tile(9, FiveDots)), false).Announce, 0);
            Assert.AreEqual(0, Timings.For(new MeldUpgradedEvent(1, pung, kong), false).Announce);
        }

        private static MeldMadeEvent Claimed(MeldType type, int size) =>
            new MeldMadeEvent(1, new Meld(type, FiveDots, Enumerable.Range(0, size).Select(id => new Tile(id, FiveDots)).ToArray(), true, 0));
    }
}

using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class PhoneFrameTests
    {
        private const float Tolerance = 0.001f;
        private const float VerticalView = 36;

        [TestCase(844, 390)]
        [TestCase(932, 430)]
        [TestCase(960, 540)]
        [TestCase(1280, 800)]
        [TestCase(1024, 768)]
        public void InterfaceAlwaysCoversTheSamePartOfTheTable(float width, float height)
        {
            var frame = PhoneFrame.AnchorsFor(new Vector2(width, height), new Rect(0, 0, width, height));
            var view = PhoneFrame.VerticalViewFor(width / height, VerticalView);

            var seenByFrame = Mathf.Tan(view * Mathf.Deg2Rad / 2) * frame.height;
            Assert.AreEqual(Mathf.Tan(VerticalView * Mathf.Deg2Rad / 2), seenByFrame, Tolerance);
            Assert.AreEqual(0.5f, frame.center.y, Tolerance);
        }

        [Test]
        public void WiderScreensKeepTheSameHeight()
        {
            var frame = PhoneFrame.AnchorsFor(new Vector2(2520, 1080), new Rect(0, 0, 2520, 1080));

            Assert.AreEqual(1, frame.height, Tolerance);
            Assert.AreEqual(VerticalView, PhoneFrame.VerticalViewFor(2520f / 1080, VerticalView), Tolerance);
        }

        [Test]
        public void NotchesMoveTheSidesIn()
        {
            var frame = PhoneFrame.AnchorsFor(new Vector2(844, 390), new Rect(47, 21, 750, 369));

            Assert.AreEqual(47f / 844, frame.xMin, Tolerance);
            Assert.AreEqual(797f / 844, frame.xMax, Tolerance);
        }
    }
}

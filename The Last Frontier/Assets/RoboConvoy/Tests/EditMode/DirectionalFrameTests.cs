using NUnit.Framework;
using UnityEngine;

namespace RoboConvoy.Tests
{
    public class DirectionalFrameTests
    {
        [TestCase(0f, 1f, 0)]
        [TestCase(1f, 0f, 4)]
        [TestCase(0f, -1f, 8)]
        [TestCase(-1f, 0f, 12)]
        [TestCase(1f, 1f, 2)]
        public void Canonical_UpIsZero_Clockwise(float x, float y, int expected) =>
            Assert.AreEqual(expected, DirectionalFrame.Index(new Vector2(x, y), 0f, true));

        [TestCase(0f, -1f, 0)]  // Art Pack v0.2: frame 00 faces down (camera)
        [TestCase(-1f, 0f, 4)]  // 04 faces left
        [TestCase(0f, 1f, 8)]   // 08 faces up (back view)
        [TestCase(1f, 0f, 12)]  // 12 faces right
        public void ArtPackOffset180(float x, float y, int expected) =>
            Assert.AreEqual(expected, DirectionalFrame.Index(new Vector2(x, y), 180f, true));

        [Test]
        public void CounterClockwise_MirrorsSideFrames() =>
            Assert.AreEqual(12, DirectionalFrame.Index(Vector2.right, 0f, false));

        [Test]
        public void AlwaysInRange()
        {
            for (var deg = -720f; deg <= 720f; deg += 7.3f)
            {
                var r = deg * Mathf.Deg2Rad;
                var i = DirectionalFrame.Index(new Vector2(Mathf.Sin(r), Mathf.Cos(r)), 180f, true);
                Assert.That(i, Is.InRange(0, 15));
            }
        }

        [Test]
        public void ZeroDirection_KeepsPrevious() =>
            Assert.AreEqual(5, DirectionalFrame.IndexWithHysteresis(Vector2.zero, 0f, true, 5, 3f));

        [Test]
        public void Hysteresis_HoldsNearBoundary_SwitchesBeyond()
        {
            // Boundary between frame 0 and 1 is at 11.25°.
            Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad));
            Assert.AreEqual(0, DirectionalFrame.IndexWithHysteresis(Dir(13f), 0f, true, 0, 3f));
            Assert.AreEqual(1, DirectionalFrame.IndexWithHysteresis(Dir(15f), 0f, true, 0, 3f));
            Assert.AreEqual(1, DirectionalFrame.IndexWithHysteresis(Dir(9.5f), 0f, true, 1, 3f));
        }
    }
}

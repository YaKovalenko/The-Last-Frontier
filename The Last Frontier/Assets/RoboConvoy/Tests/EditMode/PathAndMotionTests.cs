using NUnit.Framework;
using UnityEngine;

namespace RoboConvoy.Tests
{
    public class PathAndMotionTests
    {
        [Test]
        public void StraightPath_LengthAndSampling()
        {
            var path = new PathProvider(new[] { new Vector2(0, 0), new Vector2(0, -10) });
            Assert.AreEqual(10f, path.Length, 1e-4f);
            Assert.AreEqual(new Vector2(0, -4), path.SamplePosition(4f));
            Assert.AreEqual(Vector2.down, path.SampleTangent(4f));
        }

        [Test]
        public void NegativeDistance_ExtendsEntrySegment()
        {
            var path = new PathProvider(new[] { new Vector2(0, 0), new Vector2(0, -10) });
            Assert.AreEqual(new Vector2(0, 2), path.SamplePosition(-2f));
        }

        [Test]
        public void CurvedPath_UniformArcLength()
        {
            var path = new PathProvider(new[]
            {
                new Vector2(-3, 10), new Vector2(3, 6), new Vector2(-3, 2), new Vector2(3, -2), new Vector2(0, -6),
            });
            const int steps = 200;
            var step = path.Length / steps;
            for (var i = 1; i <= steps; i++)
            {
                var d = Vector2.Distance(path.SamplePosition((i - 1) * step), path.SamplePosition(i * step));
                Assert.That(d, Is.EqualTo(step).Within(step * 0.05f), $"Step {i}");
            }
        }

        [Test]
        public void EndpointsArePreserved()
        {
            var a = new Vector2(-3, 10);
            var b = new Vector2(0, -6);
            var path = new PathProvider(new[] { a, new Vector2(3, 6), new Vector2(-3, 2), b });
            Assert.That(Vector2.Distance(path.SamplePosition(0f), a), Is.LessThan(1e-4f));
            Assert.That(Vector2.Distance(path.SamplePosition(path.Length), b), Is.LessThan(1e-4f));
        }

        [Test]
        public void Motion_StableSpacing_AndReachedEnd()
        {
            var motion = new ConvoyMotion(pathLength: 10f, speed: 2f, spacing: 0.9f);
            Assert.IsFalse(motion.IsBeforeEntry(0));
            Assert.IsTrue(motion.IsBeforeEntry(1));
            motion.Tick(5f);
            Assert.AreEqual(10f, motion.DistanceOf(0), 1e-4f);
            Assert.AreEqual(10f - 3 * 0.9f, motion.DistanceOf(3), 1e-4f);
            Assert.IsTrue(motion.HasReachedEnd(0));
            Assert.IsFalse(motion.HasReachedEnd(1));
        }
    }
}

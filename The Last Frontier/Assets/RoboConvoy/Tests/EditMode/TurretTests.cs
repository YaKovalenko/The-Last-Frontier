using NUnit.Framework;
using UnityEngine;

namespace RoboConvoy.Tests
{
    public class TurretTests
    {
        [Test] // G01
        public void Hold_FirstShotImmediate_ThenAtFireRate()
        {
            var cd = new FireCooldown(4f);
            Assert.AreEqual(1, cd.Tick(0.016f, true));
            var shots = 0;
            for (var i = 0; i < 100; i++) shots += cd.Tick(0.01f, true); // 1 second
            Assert.AreEqual(4, shots, "4 shots/s while holding");
        }

        [Test] // G02
        public void Release_StopsFiring()
        {
            var cd = new FireCooldown(4f);
            cd.Tick(0.01f, true);
            var shots = 0;
            for (var i = 0; i < 100; i++) shots += cd.Tick(0.01f, false);
            Assert.AreEqual(0, shots);
        }

        [Test]
        public void RapidTaps_CannotExceedFireRate()
        {
            var cd = new FireCooldown(4f);
            var shots = 0;
            for (var i = 0; i < 100; i++) shots += cd.Tick(0.01f, i % 2 == 0); // tap every other 10 ms frame for 1 s
            Assert.LessOrEqual(shots, 5);
        }

        [Test]
        public void IdleAfterRelease_NextPressFiresImmediately()
        {
            var cd = new FireCooldown(4f);
            cd.Tick(0.01f, true);
            cd.Tick(1f, false);
            Assert.AreEqual(1, cd.Tick(0.01f, true));
        }

        [Test]
        public void Aim_TooCloseKeepsPrevious()
        {
            var prev = new Vector2(0.6f, 0.8f);
            Assert.AreEqual(prev, AimMath.Direction(Vector2.zero, new Vector2(0.01f, 0f), prev));
            Assert.AreEqual(Vector2.up, AimMath.Direction(Vector2.zero, new Vector2(0f, 5f), prev));
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;

namespace RoboConvoy.Tests
{
    public class DamageResolverTests
    {
        private const int Std = 100, Weak = 80, Splash = 60;

        private static (Convoy, DamageResolver) Make(params ModuleKind[] kinds)
        {
            var convoy = new Convoy(kinds, k => k == ModuleKind.WeakPoint ? Weak : Std);
            return (convoy, new DamageResolver(convoy, Splash));
        }

        private static ModuleKind[] Layout(int weakIndex, int count = 8)
        {
            var kinds = new ModuleKind[count];
            kinds[weakIndex] = ModuleKind.WeakPoint;
            return kinds;
        }

        [Test]
        public void Hit_ReducesOnlyTarget()
        {
            var (convoy, resolver) = Make(Layout(3));
            Assert.IsTrue(resolver.ApplyHit(5, 20));
            Assert.AreEqual(80, convoy[5].Hp);
            for (var i = 0; i < 8; i++) if (i != 5) Assert.AreEqual(convoy[i].MaxHp, convoy[i].Hp);
        }

        [Test]
        public void Overkill_ClampsToZero_DestroyedEventOnce()
        {
            var (convoy, resolver) = Make(Layout(3));
            var destroyed = 0;
            resolver.ModuleDestroyed += (_, __) => destroyed++;
            resolver.ApplyHit(0, 250);
            Assert.AreEqual(0, convoy[0].Hp);
            Assert.IsFalse(resolver.ApplyHit(0, 20), "Dead module must ignore hits");
            Assert.AreEqual(1, destroyed);
            Assert.AreEqual(7, convoy.AliveCount);
        }

        [Test] // G05
        public void WeakPointDeath_SplashesBothNeighboursOnce()
        {
            var (convoy, resolver) = Make(Layout(3));
            var chain = 0;
            resolver.ChainReaction += (_, hits) => { chain++; Assert.AreEqual(2, hits); };
            resolver.ApplyHit(3, Weak);
            Assert.AreEqual(1, chain);
            Assert.AreEqual(Std - Splash, convoy[2].Hp);
            Assert.AreEqual(Std - Splash, convoy[4].Hp);
            Assert.AreEqual(Std, convoy[1].Hp);
            Assert.AreEqual(Std, convoy[5].Hp);
        }

        [Test] // G06
        public void DeadNeighbour_NoSplashThroughGap()
        {
            var (convoy, resolver) = Make(Layout(3));
            resolver.ApplyHit(2, Std);
            resolver.ApplyHit(3, Weak);
            Assert.AreEqual(Std, convoy[1].Hp, "Splash must not jump over destroyed module");
            Assert.AreEqual(Std - Splash, convoy[4].Hp);
        }

        [TestCase(0)]
        [TestCase(7)] // G06
        public void EdgeWeakPoint_HitsSingleNeighbour(int weak)
        {
            var (convoy, resolver) = Make(Layout(weak));
            var hits = -1;
            resolver.ChainReaction += (_, h) => hits = h;
            Assert.DoesNotThrow(() => resolver.ApplyHit(weak, Weak));
            Assert.AreEqual(1, hits);
        }

        [Test]
        public void SplashCanKill_CountsProgress()
        {
            var (convoy, resolver) = Make(Layout(3));
            resolver.ApplyHit(2, 50);
            var destroyedOrder = new List<int>();
            resolver.ModuleDestroyed += (m, _) => destroyedOrder.Add(m.Index);
            resolver.ApplyHit(3, Weak);
            CollectionAssert.AreEqual(new[] { 3, 2 }, destroyedOrder);
            Assert.AreEqual(6, convoy.AliveCount);
        }
    }
}

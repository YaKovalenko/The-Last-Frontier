using NUnit.Framework;

namespace RoboConvoy.Tests
{
    public class WaveReactorTests
    {
        private Convoy _convoy;
        private DamageResolver _resolver;
        private Reactor _reactor;
        private ConvoyMotion _motion;
        private GameSession _session;

        [SetUp]
        public void SetUp()
        {
            var kinds = new ModuleKind[8];
            kinds[3] = ModuleKind.WeakPoint;
            _convoy = new Convoy(kinds, k => k == ModuleKind.WeakPoint ? 80 : 100);
            _resolver = new DamageResolver(_convoy, 60);
            _reactor = new Reactor(1000);
            _motion = new ConvoyMotion(10f, 1f, 1f);
            _session = new GameSession(_convoy, _resolver, _reactor, new WavePlan(3, 0.5f, 0.1f, 1f, 250), _motion);
            _session.Begin();
        }

        [TearDown]
        public void TearDown() => _session.Dispose();

        private void KillAll() { for (var i = 0; i < 8; i++) _resolver.ApplyHit(i, 10000); }

        [Test]
        public void ArrivingModule_DamagesReactorAndLeaves_NoDefeat()
        {
            _session.ReportReachedReactor(0);
            _session.ResolveTick();
            Assert.AreEqual(750, _reactor.Hp);
            Assert.IsFalse(_convoy[0].IsAlive);
            Assert.IsTrue(_convoy[0].Escaped);
            Assert.AreEqual(GameState.Playing, _session.State);
        }

        [Test]
        public void ReactorAtZero_Defeat()
        {
            for (var i = 0; i < 4; i++) _session.ReportReachedReactor(i);
            _session.ResolveTick();
            Assert.AreEqual(GameState.Defeat, _session.State);
        }

        [Test]
        public void ClearedWave_NextWaveAfterGap_WithMoreHp()
        {
            var started = -1;
            _session.WaveStarted += w => started = w;
            KillAll();
            _session.ResolveTick();
            Assert.AreEqual(GameState.Playing, _session.State);
            Assert.IsTrue(_session.BetweenWaves);
            _session.AdvanceTime(1.1f);
            Assert.AreEqual(1, started);
            Assert.AreEqual(8, _convoy.AliveCount);
            Assert.AreEqual(150, _convoy[0].MaxHp);
            Assert.AreEqual(120, _convoy[3].MaxHp);
            Assert.AreEqual(0f, _motion.HeadDistance);
        }

        [Test]
        public void LastWaveCleared_Victory_CountsAllWaves()
        {
            GameResult? result = null;
            _session.Finished += r => result = r;
            for (var w = 0; w < 3; w++) { KillAll(); _session.ResolveTick(); _session.AdvanceTime(2f); }
            Assert.AreEqual(GameState.Victory, _session.State);
            Assert.AreEqual(24, result.Value.Destroyed);
            Assert.AreEqual(24, result.Value.Total);
        }

        [Test]
        public void Wallet_SpendOnlyWhenAffordable()
        {
            var w = new Wallet(100);
            Assert.IsFalse(w.TrySpend(120));
            Assert.IsTrue(w.TrySpend(100));
            Assert.AreEqual(0, w.Coins);
        }

        [Test]
        public void Reactor_RepairCapsAtMax()
        {
            _reactor.Damage(300);
            _reactor.Repair(1000);
            Assert.AreEqual(1000, _reactor.Hp);
        }
    }
}

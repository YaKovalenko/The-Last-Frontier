using NUnit.Framework;

namespace RoboConvoy.Tests
{
    public class GameSessionTests
    {
        private Convoy _convoy;
        private DamageResolver _resolver;
        private GameSession _session;

        [SetUp]
        public void SetUp()
        {
            var kinds = new ModuleKind[8];
            kinds[3] = ModuleKind.WeakPoint;
            _convoy = new Convoy(kinds, k => k == ModuleKind.WeakPoint ? 80 : 100);
            _resolver = new DamageResolver(_convoy, 60);
            _session = new GameSession(_convoy, _resolver);
            _session.Begin();
        }

        [TearDown]
        public void TearDown() => _session.Dispose();

        private void KillAll() { for (var i = 0; i < 8; i++) _resolver.ApplyHit(i, 1000); }

        [Test] // G07
        public void AllDestroyed_VictoryOnce()
        {
            var finished = 0;
            _session.Finished += r => { finished++; Assert.AreEqual(Outcome.Victory, r.Outcome); Assert.AreEqual(8, r.Destroyed); };
            KillAll();
            _session.ResolveTick();
            _session.ResolveTick();
            Assert.AreEqual(1, finished);
            Assert.AreEqual(GameState.Victory, _session.State);
        }

        [Test] // G08
        public void AliveReachesReactor_Defeat()
        {
            _session.ReportReachedReactor(0);
            _session.ResolveTick();
            Assert.AreEqual(GameState.Defeat, _session.State);
            Assert.AreEqual(Outcome.Defeat, _session.Result.Value.Outcome);
        }

        [Test] // G09
        public void ReachedButKilledSameTick_NotDefeat()
        {
            _session.ReportReachedReactor(0);
            _resolver.ApplyHit(0, 1000);
            _session.ResolveTick();
            Assert.AreEqual(GameState.Playing, _session.State);
        }

        [Test] // G09
        public void LastModuleKilledWhileAnotherAliveReached_Defeat()
        {
            for (var i = 1; i < 8; i++) _resolver.ApplyHit(i, 1000);
            _session.ReportReachedReactor(0);
            _session.ResolveTick();
            Assert.AreEqual(GameState.Defeat, _session.State);
        }

        [Test] // G09
        public void LastReachedKilledInSameTick_Victory()
        {
            for (var i = 1; i < 8; i++) _resolver.ApplyHit(i, 1000);
            _session.ReportReachedReactor(0);
            _resolver.ApplyHit(0, 1000);
            _session.ResolveTick();
            Assert.AreEqual(GameState.Victory, _session.State);
        }

        [Test]
        public void Paused_DoesNotFinishOrAdvanceTime()
        {
            _session.Pause();
            _session.AdvanceTime(1f);
            KillAll();
            _session.ResolveTick();
            Assert.AreEqual(GameState.Paused, _session.State);
            Assert.AreEqual(0f, _session.ElapsedSeconds);
        }

        [Test]
        public void Progress_ReportsDestroyedOverTotal()
        {
            int lastDestroyed = -1, lastTotal = -1;
            _session.ProgressChanged += (d, t) => { lastDestroyed = d; lastTotal = t; };
            _resolver.ApplyHit(3, 80); // weak point + splash, no kills of neighbours
            Assert.AreEqual(1, lastDestroyed);
            Assert.AreEqual(8, lastTotal);
        }
    }
}

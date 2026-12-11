using System;
using Zenject;

namespace RoboConvoy
{
    public class BattleSoundtrack : IInitializable, IDisposable
    {
        private readonly AudioService _audio;
        private readonly GameSession _session;

        public BattleSoundtrack(AudioService audio, GameSession session)
        {
            _audio = audio;
            _session = session;
        }

        public void Initialize()
        {
            _audio.PlayMusic("music_battle", 0.4f);
            _audio.Loop("sfx_convoy_loop", true, 0.18f);
            _audio.Loop("sfx_reactor_hum", true, 0.12f);
            _session.Finished += OnFinished;
        }

        public void Dispose()
        {
            _audio.StopAllLoops();
            _session.Finished -= OnFinished;
        }

        private void OnFinished(GameResult result)
        {
            _audio.StopAllLoops();
            _audio.StopMusic(0.3f);
            _audio.Play(result.Outcome == Outcome.Defeat ? "stinger_defeat" : "stinger_victory", 1f, 0f);
        }
    }
}

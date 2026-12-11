using System;
using Zenject;

namespace RoboConvoy
{
    public class BattleSoundtrack : IInitializable, IDisposable
    {
        private readonly AudioService _audio;
        private readonly GameSession _session;
        private readonly ResultDelay _result;

        public BattleSoundtrack(AudioService audio, GameSession session, ResultDelay result)
        {
            _audio = audio;
            _session = session;
            _result = result;
        }

        public void Initialize()
        {
            _audio.PlayMusic("music_battle", 0.4f);
            _audio.Loop("sfx_convoy_loop", true, 0.18f);
            _audio.Loop("sfx_reactor_hum", true, 0.12f);
            _session.Finished += OnFinished;
            _result.Elapsed += OnResultShown;
        }

        public void Dispose()
        {
            _audio.StopAllLoops();
            _session.Finished -= OnFinished;
            _result.Elapsed -= OnResultShown;
        }

        private void OnFinished(GameResult result)
        {
            _audio.StopAllLoops();
            _audio.StopMusic(0.3f);
        }

        private void OnResultShown(GameResult result)
        {
            _audio.Play(result.Outcome == Outcome.Defeat ? "stinger_defeat" : "stinger_victory", 1f, 0f, 0f);
            _audio.PlayMusic("music_menu", 0.35f, 2.5f);
        }
    }
}

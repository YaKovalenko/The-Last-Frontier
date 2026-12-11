using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoboConvoy
{
    public class SceneFlow
    {
        public bool IsLoading { get; private set; }

        public event Action BeforeTransition;

        public bool LoadMainMenu() => Load(SceneNames.MainMenu);
        public bool LoadGameplay() => Load(SceneNames.Gameplay);

        private bool Load(string scene)
        {
            if (IsLoading) return false;
            IsLoading = true;

            BeforeTransition?.Invoke();
            Time.timeScale = 1f;
            var op = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            if (op == null) return Fail(scene);
            op.completed += _ => IsLoading = false;
            return true;
        }

        private bool Fail(string scene)
        {
            IsLoading = false;
            Debug.LogError($"[SceneFlow] Scene '{scene}' is not in Build Settings.");
            return false;
        }
    }
}

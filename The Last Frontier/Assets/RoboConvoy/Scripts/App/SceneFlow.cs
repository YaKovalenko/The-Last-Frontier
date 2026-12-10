using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoboConvoy
{
    /// <summary>Single-mode scene loading with a guard against double transitions.</summary>
    public sealed class SceneFlow
    {
        public bool IsLoading { get; private set; }

        /// <summary>Raised before the current scene is unloaded so scene owners can stop work.</summary>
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
            if (op == null)
            {
                IsLoading = false;
                Debug.LogError($"[SceneFlow] Scene '{scene}' is not in Build Settings.");
                return false;
            }

            op.completed += _ => IsLoading = false;
            return true;
        }
    }
}

using UnityEngine;

namespace RoboConvoy
{
    /// <summary>App-lifetime choice of the level to play; persisted between sessions.</summary>
    public sealed class LevelSelection
    {
        private const string Key = "RoboConvoy.Level";

        public int Index { get; private set; } = PlayerPrefs.GetInt(Key, 0);

        public void Select(int index)
        {
            Index = Mathf.Max(0, index);
            PlayerPrefs.SetInt(Key, Index);
        }

        /// <summary>Moves to the next level, wrapping to the first after the last.</summary>
        public void Advance(int levelCount) => Select(levelCount <= 0 ? 0 : (Index + 1) % levelCount);
    }
}

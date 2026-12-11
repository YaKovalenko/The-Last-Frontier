using UnityEngine;

namespace RoboConvoy
{
    public class LevelSelection
    {
        private const string Key = "RoboConvoy.Level";

        public int Index { get; private set; } = PlayerPrefs.GetInt(Key, 0);

        public void Select(int index)
        {
            Index = Mathf.Max(0, index);
            PlayerPrefs.SetInt(Key, Index);
        }

        public void Advance(int levelCount) => Select(levelCount <= 0 ? 0 : (Index + 1) % levelCount);
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Ordered list of level prefabs. Add a level: RoboConvoy ▸ New Level (copies the last one).</summary>
    [CreateAssetMenu(menuName = "RoboConvoy/Level Catalog", fileName = "LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelDefinition> levels = new List<LevelDefinition>();

        public int Count => levels.Count;
        public IReadOnlyList<LevelDefinition> Levels => levels;

        public LevelDefinition Get(int index) =>
            levels.Count == 0 ? null : levels[Mathf.Clamp(index, 0, levels.Count - 1)];
    }
}

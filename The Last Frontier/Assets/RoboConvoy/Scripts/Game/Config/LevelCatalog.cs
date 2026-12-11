using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    [CreateAssetMenu(menuName = "RoboConvoy/Level Catalog", fileName = "LevelCatalog")]
    public class LevelCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelDefinition> levels = new List<LevelDefinition>();

        public int Count => levels.Count;
        public IReadOnlyList<LevelDefinition> Levels => levels;

        public LevelDefinition Get(int index) =>
            levels.Count == 0 ? null : levels[Mathf.Clamp(index, 0, levels.Count - 1)];
    }
}

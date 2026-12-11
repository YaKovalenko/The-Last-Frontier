using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class RoadBuilder
    {
        public const string CanyonMaterial = "Road_Canyon";

        public static RouteVisual Create(Transform parent)
        {
            var line = NewChild("Road", parent).AddComponent<LineRenderer>();
            ConfigureLine(line);
            ApplyTexture(line, "Road", ArtDir + "/Level/road_tile.png");
            var visual = line.gameObject.AddComponent<RouteVisual>();
            SetRefs(visual, ("road", line), ("arrowSprite", LoadSprite("/Level/road_arrow.png")));
            SetFloat(visual, "arrowWidth", 62f / PixelsPerUnit);
            SetFloat(visual, "visibleHalfWidth", RefWidth * 0.5f / PixelsPerUnit - 0.3f);
            SetInt(visual, "arrowSortingOrder", OrderRoad + 1);
            return visual;
        }

        public static void ApplyCanyon(LineRenderer road) => ApplyTexture(road, CanyonMaterial, ArtDir + "/Level/road_tile_canyon.png");

        private static void ConfigureLine(LineRenderer line)
        {
            line.useWorldSpace = true;
            line.widthMultiplier = RoadWidthPx / PixelsPerUnit;
            line.numCornerVertices = 4;
            line.textureMode = LineTextureMode.Tile;
            line.alignment = LineAlignment.TransformZ;
            line.sortingOrder = OrderRoad;
        }

        private static void ApplyTexture(LineRenderer road, string material, string file)
        {
            road.sharedMaterial = ParticleMaterial(material, file);
            road.startColor = road.endColor = Color.white;
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            var tileLength = tex != null ? road.widthMultiplier * tex.width / (float)tex.height : 5f;
            road.textureScale = new Vector2(1f / tileLength, 1f);
        }
    }
}

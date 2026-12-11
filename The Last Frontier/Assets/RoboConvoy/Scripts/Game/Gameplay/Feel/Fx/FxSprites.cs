using UnityEngine;

namespace RoboConvoy
{
    public class FxSprites
    {
        private readonly Transform _root;

        public FxSprites(FeelSettings settings) => _root = settings.Root;

        public SpriteRenderer Create(string name, Sprite sprite, float width, int order)
        {
            var sr = Create(name, sprite, order);
            sr.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            return sr;
        }

        public SpriteRenderer Create(string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        public Transform Root => _root;
    }
}

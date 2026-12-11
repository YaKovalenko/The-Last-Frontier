using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class FxSprites
    {
        private readonly Transform _root;
        private readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>(32);

        public FxSprites(FeelSettings settings) => _root = settings.Root;

        public Transform Root => _root;

        public SpriteRenderer Create(string name, Sprite sprite, float width, int order)
        {
            var sr = Create(name, sprite, order);
            sr.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            return sr;
        }

        public SpriteRenderer Create(string name, Sprite sprite, int order)
        {
            var sr = _free.Count > 0 ? _free.Pop() : New();
            Reset(sr, name);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        public void Release(SpriteRenderer sr)
        {
            if (sr == null) return;
            sr.gameObject.SetActive(false);
            _free.Push(sr);
        }

        private SpriteRenderer New()
        {
            var go = new GameObject();
            go.transform.SetParent(_root, false);
            return go.AddComponent<SpriteRenderer>();
        }

        private static void Reset(SpriteRenderer sr, string name)
        {
            sr.name = name;
            sr.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            sr.transform.localScale = Vector3.one;
            sr.color = Color.white;
            sr.flipX = false;
            sr.gameObject.SetActive(true);
        }
    }
}

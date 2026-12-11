using UnityEngine;

namespace RoboConvoy
{
    public class WreckSpawner
    {
        private readonly FeelSettings _settings;
        private readonly FxSprites _sprites;
        private readonly DecalLayer _decals;
        private readonly ConvoyPositions _positions;

        public WreckSpawner(FeelSettings settings, FxSprites sprites, DecalLayer decals, ConvoyPositions positions)
        {
            _settings = settings;
            _sprites = sprites;
            _decals = decals;
            _positions = positions;
        }

        public void Spawn(int index)
        {
            Scorch(_positions.Module(index));
            Wreck(_positions.Body(index));
        }

        private void Scorch(Vector2 at)
        {
            var scorches = _settings.Scorches;
            if (scorches.Length == 0) return;
            var sprite = scorches[Random.Range(0, scorches.Length)];
            var sr = _sprites.Create("Scorch", sprite, _settings.ScorchWidth, _settings.ScorchOrder);
            sr.transform.SetPositionAndRotation(at + Vector2.down * 0.2f, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            _decals.Add(sr, _settings.ScorchLife);
        }

        private void Wreck(SpriteRenderer body)
        {
            if (body == null || body.sprite == null) return;
            var sr = _sprites.Create("Wreck", body.sprite, body.sortingOrder - 1);
            sr.transform.SetPositionAndRotation(body.transform.position, body.transform.rotation);
            sr.transform.localScale = body.transform.lossyScale;
            sr.flipX = body.flipX;
            sr.color = FeelColors.Wreck;
            _decals.Add(sr, _settings.WreckLife);
        }
    }
}

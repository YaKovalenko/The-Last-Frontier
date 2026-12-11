using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Game feel layered on top of the rules (never changes them): damage numbers, camera shake, hit-stop on the
    /// weak point, start/chain banners and a red danger vignette while the leader nears the reactor.
    /// </summary>
    public sealed class FeelDirector : MonoBehaviour
    {
        [SerializeField] private CameraShake shake;
        [SerializeField] private FloatingText numberPrefab;
        [SerializeField] private RectTransform banner;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private Image dangerVignette;

        [Header("Turret / reactor")]
        [SerializeField] private Sprite[] chargeFrames = new Sprite[0];
        [SerializeField] private float chargeWidth = 0.5f;
        [SerializeField] private Sprite[] reactorHitFrames = new Sprite[0];
        [SerializeField] private float reactorHitWidth = 3.4f;
        [SerializeField] private float frameRate = 14f;

        [Header("Leftovers")]
        [SerializeField] private Sprite[] scorches = new Sprite[0];
        [SerializeField] private Sprite wreckStandard;
        [SerializeField] private Sprite wreckWeak;
        [SerializeField] private float wreckWidth = 1.35f;
        [SerializeField] private float scorchWidth = 1.7f;
        [SerializeField] private int scorchOrder = 3;

        [Header("Tuning")]
        [SerializeField] private float killShake = 0.35f;
        [SerializeField] private float chainShake = 0.8f;
        [SerializeField] private float hitStop = 0.09f;
        [SerializeField] private float dangerFrom = 0.72f; // share of the path the leader has covered
        [SerializeField] private float bannerTime = 1.3f;

        private static readonly Color HitColor = new Color(1f, 0.93f, 0.55f);
        private static readonly Color SplashColor = new Color(1f, 0.45f, 0.25f);
        private static readonly Color KillColor = new Color(1f, 0.3f, 0.2f);

        private readonly List<FloatingText> _numbers = new List<FloatingText>();
        private DamageResolver _damage;
        private GameSession _session;
        private ConvoyController _convoy;
        private ConvoyMotion _motion;
        private float _stopLeft;
        private float _bannerAge = 99f;
        private int _kills;
        private TurretController _turret;
        private TurretView _turretView;
        private TurretInput _input;
        private LevelDefinition _level;
        private SpriteRenderer _charge, _reactorHit;
        private float _reactorHitAge = -1f;

        [Inject]
        public void Construct(DamageResolver damage, GameSession session, ConvoyController convoy, ConvoyMotion motion,
            TurretController turret, TurretView turretView, TurretInput input, LevelDefinition level, HapticsService haptics)
        {
            _haptics = haptics;
            _turret = turret;
            _turretView = turretView;
            _input = input;
            _level = level;
            _damage = damage;
            _session = session;
            _convoy = convoy;
            _motion = motion;
        }

        private void Start()
        {
            _damage.ModuleDamaged += OnDamaged;
            _damage.ModuleDestroyed += OnDestroyed;
            _damage.ChainReaction += OnChain;
            ShowBanner("DEFEND THE REACTOR!");
            _session.Finished += OnFinished;
            if (chargeFrames.Length > 0) _charge = Renderer("TurretCharge", chargeFrames[0], chargeWidth, 2100);
            if (reactorHitFrames.Length > 0)
            {
                _reactorHit = Renderer("ReactorHit", reactorHitFrames[0], reactorHitWidth, 9);
                _reactorHit.enabled = false;
            }
            if (dangerVignette != null) dangerVignette.color = new Color(1f, 0f, 0f, 0f);
        }

        private void OnDestroy()
        {
            if (_damage == null) return;
            _damage.ModuleDamaged -= OnDamaged;
            _damage.ModuleDestroyed -= OnDestroyed;
            _session.Finished -= OnFinished;
            _damage.ChainReaction -= OnChain;
            if (_stopLeft > 0f && Time.timeScale > 0f) Time.timeScale = 1f;
        }

        private SpriteRenderer Renderer(string name, Sprite sprite, float width, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private HapticsService _haptics;

        private void OnFinished(GameResult result)
        {
            _haptics?.Play(result.Outcome == Outcome.Defeat ? HapticKind.Heavy : HapticKind.Success);
            if (result.Outcome != Outcome.Defeat || _reactorHit == null) return;
            _reactorHit.transform.position = _level.Reactor.position + Vector3.up * 0.5f;
            _reactorHit.enabled = true;
            _reactorHitAge = 0f;
        }

        private Vector2 At(int index) => _convoy.Views[index].Position;

        private void OnDamaged(ConvoyModule m, int amount, DamageCause cause) =>
            Number(At(m.Index), amount.ToString(), cause == DamageCause.Splash ? SplashColor : HitColor,
                cause == DamageCause.Splash ? 1.35f : 1f);

        private void OnDestroyed(ConvoyModule m, DamageCause cause)
        {
            _kills++;
            if (shake != null) shake.Add(m.Kind == ModuleKind.WeakPoint ? chainShake : killShake);
            if (m.Kind == ModuleKind.WeakPoint) HitStop();
            Leftovers(At(m.Index), m.Kind);
            if (_session.Destroyed == _session.Total) ShowBanner("CONVOY DESTROYED!");
            else if (_kills >= 2 && cause == DamageCause.Splash) Number(At(m.Index), "KO!", KillColor, 1.6f);
        }

        private void OnChain(ConvoyModule source, int hits) => ShowBanner(hits > 1 ? $"CHAIN REACTION x{hits}!" : "CHAIN REACTION!");

        /// <summary>Scorch on the road and a smoking wreck stay where a robot died.</summary>
        private void Leftovers(Vector2 at, ModuleKind kind)
        {
            if (scorches.Length > 0)
                Decal("Scorch", scorches[Random.Range(0, scorches.Length)], at + Vector2.down * 0.2f, scorchWidth, scorchOrder,
                    Random.Range(0f, 360f));
            var wreck = kind == ModuleKind.WeakPoint && wreckWeak != null ? wreckWeak : wreckStandard;
            if (wreck != null) Decal("Wreck", wreck, at, wreckWidth, 1000 - Mathf.RoundToInt(at.y * 20f) - 5, 0f);
        }

        private void Decal(string name, Sprite sprite, Vector2 at, float width, int order, float angle)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, angle));
            go.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
        }

        private void HitStop()
        {
            if (_session.State != GameState.Playing) return;
            _stopLeft = hitStop;
            Time.timeScale = 0.05f;
        }

        private void Number(Vector2 at, string value, Color color, float scale)
        {
            if (numberPrefab == null) return;
            FloatingText item = null;
            foreach (var n in _numbers) if (n.IsDone) { item = n; break; }
            if (item == null)
            {
                item = Instantiate(numberPrefab, transform);
                _numbers.Add(item);
            }
            item.Show(at, value, color, scale);
        }

        private void ShowBanner(string text)
        {
            if (banner == null) return;
            bannerText.text = text;
            _bannerAge = 0f;
            banner.gameObject.SetActive(true);
        }

        private void Update()
        {
            var dt = Time.unscaledDeltaTime;

            if (_charge != null)
            {
                var on = _input.IsHeld && _session.State == GameState.Playing;
                _charge.enabled = on;
                if (on)
                {
                    _charge.transform.position = _turretView.MuzzlePosition(_level.TurretPivot.position);
                    _charge.sprite = chargeFrames[(int)(Time.time * frameRate) % chargeFrames.Length];
                }
            }
            if (_reactorHitAge >= 0f)
            {
                _reactorHitAge += dt;
                _reactorHit.sprite = reactorHitFrames[(int)(_reactorHitAge * frameRate) % reactorHitFrames.Length];
            }

            if (_stopLeft > 0f)
            {
                _stopLeft -= dt;
                // Pause sets timeScale 0 itself; only undo our own slowdown.
                if (_stopLeft <= 0f && Time.timeScale > 0f) Time.timeScale = 1f;
            }

            if (banner != null && banner.gameObject.activeSelf)
            {
                _bannerAge += dt;
                var t = _bannerAge / bannerTime;
                var inK = PopIn.BackOut(_bannerAge / 0.25f);
                var outK = t > 0.8f ? 1f - (t - 0.8f) / 0.2f : 1f;
                banner.localScale = Vector3.one * (inK * Mathf.Max(outK, 0f));
                if (t >= 1f) banner.gameObject.SetActive(false);
            }

            if (dangerVignette != null)
            {
                var lead = 0f; // furthest alive module decides the danger
                var views = _convoy.Views;
                for (var i = 0; i < views.Count; i++)
                    if (views[i].IsAlive) lead = Mathf.Max(lead, _motion.DistanceOf(i));
                var progress = _motion.PathLength > 0f ? lead / _motion.PathLength : 0f;
                var danger = _session.State == GameState.Playing ? Mathf.InverseLerp(dangerFrom, 1f, progress) : 0f;
                var pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * (4f + danger * 6f));
                dangerVignette.color = new Color(1f, 1f, 1f, danger * 0.85f * pulse);
            }
        }
    }
}

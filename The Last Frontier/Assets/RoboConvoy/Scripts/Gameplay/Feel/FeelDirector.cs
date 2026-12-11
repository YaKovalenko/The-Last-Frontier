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

        [Header("Waves / abilities")]
        [SerializeField] private Sprite rocketSprite;
        [SerializeField] private float rocketWidth = 0.55f;
        [SerializeField] private Color boltColor = new Color(0.55f, 0.9f, 1f, 1f);
        [SerializeField] private Material boltMaterial;
        [SerializeField] private Sprite[] rocketExplosion = new Sprite[0];
        [SerializeField] private float rocketExplosionWidth = 1.6f;
        [SerializeField] private Sprite coinPop;
        [SerializeField] private Sprite shieldCap;
        private readonly List<(SpriteRenderer sr, Sprite[] frames, float age, float life, Vector2 rise)> _anims = new List<(SpriteRenderer, Sprite[], float, float, Vector2)>();

        private void Spawn(string name, Sprite[] frames, Vector2 at, float width, float life, Vector2 rise, int order = 2300)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null) return;
            var sr = Renderer(name, frames[0], width, order);
            sr.transform.position = at;
            _anims.Add((sr, frames, 0f, life, rise));
        }

        private void UpdateAnims(float dt)
        {
            for (var i = _anims.Count - 1; i >= 0; i--)
            {
                var (sr, frames, age, life, rise) = _anims[i];
                age += dt;
                if (age >= life) { Destroy(sr.gameObject); _anims.RemoveAt(i); continue; }
                var k = age / life;
                sr.sprite = frames[Mathf.Min(frames.Length - 1, (int)(k * frames.Length))];
                sr.transform.position += (Vector3)(rise * dt);
                if (frames.Length == 1) { var c = sr.color; c.a = 1f - k * k; sr.color = c; sr.transform.localScale *= 1f + dt * 0.4f; }
                _anims[i] = (sr, frames, age, life, rise);
            }
        }
        private static readonly Color CoinColor = new Color(1f, 0.82f, 0.2f);
        private static readonly Color ReactorDamageColor = new Color(1f, 0.25f, 0.2f);
        private static readonly Color RepairColor = new Color(0.45f, 1f, 0.5f);

        [InjectOptional] private UpgradeService _upgrades;
        [InjectOptional] private Wallet _wallet;
        private readonly List<(Transform t, Vector2 from, int target, float age)> _rockets = new List<(Transform, Vector2, int, float)>();
        private readonly List<Vector2> _boltPoints = new List<Vector2>();
        private LineRenderer _bolt;
        private float _boltLeft, _reactorHitStop = -1f;
        private Vector2 _lastKillAt;
        private float _lastAim;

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
            _session.ModuleEscaped += OnEscaped;
            _session.WaveStarted += OnWaveStarted;
            if (_wallet != null) _wallet.Changed += OnCoins;
            if (_upgrades != null)
            {
                _upgrades.RocketLaunched += OnRocket;
                _upgrades.TeslaZapped += OnTesla;
                _upgrades.Repaired += OnRepaired;
            }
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
            _session.ModuleEscaped -= OnEscaped;
            _session.WaveStarted -= OnWaveStarted;
            if (_wallet != null) _wallet.Changed -= OnCoins;
            if (_upgrades != null)
            {
                _upgrades.RocketLaunched -= OnRocket;
                _upgrades.TeslaZapped -= OnTesla;
                _upgrades.Repaired -= OnRepaired;
            }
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
            _reactorHitStop = -1f;
            _reactorHit.enabled = true;
            _reactorHitAge = 0f;
        }

        private Vector2 ReactorAt => (Vector2)_level.Reactor.position + Vector2.up * 0.6f;

        private void OnEscaped(ConvoyModule m)
        {
            if (shake != null) shake.Add(chainShake);
            _haptics?.Play(HapticKind.Heavy);
            Number(ReactorAt, "REACTOR HIT!", ReactorDamageColor, 1.4f);
            if (_reactorHit == null) return;
            _reactorHit.transform.position = _level.Reactor.position + Vector3.up * 0.5f;
            _reactorHit.enabled = true;
            _reactorHitAge = 0f;
            _reactorHitStop = 0.6f;
        }

        private void OnWaveStarted(int wave)
        {
            if (wave == 0) return;
            ShowBanner(wave + 1 == _session.WaveCount ? "FINAL WAVE!" : $"WAVE {wave + 1}!");
        }

        private void OnCoins(int coins, int delta)
        {
            if (delta > 0 && coinPop != null) Spawn("CoinPop", new[] { coinPop }, _lastKillAt + Vector2.up * 0.3f, 0.7f, 0.7f, Vector2.up * 1.2f);
            if (delta > 0) Number(_lastKillAt + Vector2.up * 0.5f, $"+{delta}", CoinColor, 0.9f);
        }

        private void OnRepaired(int amount)
        {
            Number(ReactorAt, $"+{amount}", RepairColor, 1.5f);
            if (shieldCap != null) Spawn("Shield", new[] { shieldCap }, (Vector2)_level.Reactor.position + Vector2.up * 0.75f, 2.6f, 1.1f, Vector2.zero, 20);
        }

        private void OnRocket(int target)
        {
            if (rocketSprite == null) return;
            var from = _turretView.MuzzlePosition(_level.TurretPivot.position);
            var sr = Renderer("Rocket", rocketSprite, rocketWidth, 2200);
            sr.color = new Color(1f, 0.75f, 0.4f);
            sr.transform.position = from;
            _rockets.Add((sr.transform, from, target, 0f));
        }

        private void OnTesla(IReadOnlyList<int> targets)
        {
            if (_bolt == null)
            {
                var go = new GameObject("TeslaBolt");
                go.transform.SetParent(transform, false);
                _bolt = go.AddComponent<LineRenderer>();
                _bolt.useWorldSpace = true;
                _bolt.widthMultiplier = 0.12f;
                _bolt.numCapVertices = 2;
                _bolt.sortingOrder = 2150;
                var aim = _turretView.GetComponentInChildren<LineRenderer>(true);
                if (boltMaterial != null) { _bolt.sharedMaterial = boltMaterial; _bolt.textureMode = LineTextureMode.Stretch; _bolt.widthMultiplier = 0.45f; }
                else if (aim != null) _bolt.sharedMaterial = aim.sharedMaterial;
                _bolt.startColor = _bolt.endColor = boltColor;
            }
            _boltPoints.Clear();
            _boltPoints.Add(_turretView.MuzzlePosition(_level.TurretPivot.position));
            foreach (var i in targets) _boltPoints.Add(At(i));
            _boltLeft = 0.28f;
            if (shake != null) shake.Add(killShake * 0.5f);
        }

        private void UpdateAbilities(float dt)
        {
            var flight = _upgrades != null ? _upgrades.RocketFlightTime : 0.35f;
            for (var i = _rockets.Count - 1; i >= 0; i--)
            {
                var (t, from, target, age) = _rockets[i];
                age += dt;
                var k = Mathf.Clamp01(age / flight);
                var to = target < _convoy.Views.Count ? At(target) : from;
                var p = Vector2.Lerp(from, to, k) + Vector2.up * Mathf.Sin(k * Mathf.PI) * 1.2f;
                var dir = p - (Vector2)t.position;
                if (dir.sqrMagnitude > 1e-6f) t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
                t.position = p;
                if (k < 1f) { _rockets[i] = (t, from, target, age); continue; }
                _rockets.RemoveAt(i);
                Destroy(t.gameObject);
                Spawn("RocketBoom", rocketExplosion, t.position, rocketExplosionWidth, 0.5f, Vector2.zero);
                if (shake != null) shake.Add(killShake);
            }

            if (_bolt == null) return;
            _boltLeft -= dt;
            _bolt.enabled = _boltLeft > 0f;
            if (!_bolt.enabled) return;
            const int seg = 6;
            _bolt.positionCount = (_boltPoints.Count - 1) * seg + 1;
            var n = 0;
            for (var s = 0; s < _boltPoints.Count - 1; s++)
            for (var j = 0; j < seg; j++)
            {
                var a = _boltPoints[s]; var b = _boltPoints[s + 1];
                var q = Vector2.Lerp(a, b, j / (float)seg);
                var nrm = Vector2.Perpendicular((b - a).normalized);
                if (j > 0) q += nrm * Random.Range(-0.18f, 0.18f);
                _bolt.SetPosition(n++, q);
            }
            _bolt.SetPosition(n, _boltPoints[_boltPoints.Count - 1]);
        }

        private Vector2 At(int index) => _convoy.Views[index].Position;

        private void OnDamaged(ConvoyModule m, int amount, DamageCause cause) =>
            Number(At(m.Index), amount.ToString(), cause == DamageCause.Splash ? SplashColor : HitColor,
                cause == DamageCause.Splash ? 1.35f : 1f);

        private void OnDestroyed(ConvoyModule m, DamageCause cause)
        {
            _kills++;
            _lastKillAt = At(m.Index);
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
                    Random.Range(0f, 360f), scorchLife);
            var wreck = kind == ModuleKind.WeakPoint && wreckWeak != null ? wreckWeak : wreckStandard;
            if (wreck != null) Decal("Wreck", wreck, at, wreckWidth, 1000 - Mathf.RoundToInt(at.y * 20f) - 5, 0f, wreckLife);
        }

        // Wrecks and scorch marks fade away so the road never fills up with piles of junk across waves.
        private readonly List<(SpriteRenderer sr, float age, float life)> _decals = new List<(SpriteRenderer, float, float)>();
        [SerializeField] private float wreckLife = 2.2f;
        [SerializeField] private float scorchLife = 4f;

        private void UpdateDecals(float dt)
        {
            for (var i = _decals.Count - 1; i >= 0; i--)
            {
                var (sr, age, life) = _decals[i];
                age += dt;
                if (sr == null || age >= life) { if (sr != null) Destroy(sr.gameObject); _decals.RemoveAt(i); continue; }
                var fade = Mathf.Clamp01((life - age) / 0.6f);
                var c = sr.color; c.a = fade; sr.color = c;
                _decals[i] = (sr, age, life);
            }
        }

        private void Decal(string name, Sprite sprite, Vector2 at, float width, int order, float angle, float life = 3f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, angle));
            go.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            _decals.Add((sr, 0f, life));
        }

        private void HitStop()
        {
            if (_session.State != GameState.Playing) return;
            _stopLeft = hitStop;
            Time.timeScale = 0.05f;
        }

        private void Number(Vector2 at, string value, Color color, float scale)
        {
            AudioService.Instance?.Play("sfx_damage_number", 0.15f, 0.12f, 0.08f);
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
            AudioService.Instance?.Play("sfx_banner", 0.5f, 0f, 0.3f);
            _bannerAge = 0f;
            banner.gameObject.SetActive(true);
        }

        private void Update()
        {
            var dt = Time.unscaledDeltaTime;
            UpdateAbilities(Time.deltaTime);
            UpdateAnims(Time.deltaTime);
            UpdateDecals(Time.deltaTime);

            if (_charge != null)
            {
                var on = _input.IsHeld && _session.State == GameState.Playing;
                _charge.enabled = on;
                AudioService.Instance?.Loop("sfx_charge", on, 0.18f);
                var angle = Mathf.Atan2(_turret.AimDirection.y, _turret.AimDirection.x) * Mathf.Rad2Deg;
                var turning = on && dt > 0f && Mathf.Abs(Mathf.DeltaAngle(_lastAim, angle)) / dt > 25f;
                _lastAim = angle;
                AudioService.Instance?.Loop("sfx_turret_rotate", turning, 0.22f);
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
                if (_reactorHitStop > 0f && _reactorHitAge >= _reactorHitStop) { _reactorHitAge = -1f; _reactorHit.enabled = false; }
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
                AudioService.Instance?.Loop("sfx_danger_alarm", danger > 0.35f, 0.3f);
            }
        }
    }
}

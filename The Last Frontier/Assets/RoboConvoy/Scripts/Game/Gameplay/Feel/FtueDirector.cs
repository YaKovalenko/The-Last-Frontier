using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace RoboConvoy
{
    public class FtueDirector : MonoBehaviour
    {
        public const string DoneKey = "RoboConvoy.FtueDone";
        private const float TipWidth = 820f;
        private const float TipMargin = 32f;

        [SerializeField] private RectTransform canvas;
        [SerializeField] private CanvasGroup root;
        [SerializeField] private Image dim;
        [SerializeField] private RectTransform hand;
        [SerializeField] private RectTransform tip;
        [SerializeField] private TMP_Text tipText;
        [SerializeField] private RectTransform focusRing;
        [SerializeField] private RectTransform arrow;
        [SerializeField] private Image handImage;
        [SerializeField] private Sprite handUp;
        [SerializeField] private Sprite handDown;
        [SerializeField] private Image icon;
        [Tooltip("Reactor, hold, weak point.")]
        [SerializeField] private Sprite[] icons = new Sprite[3];

        [Header("Tuning")]
        [SerializeField] private float introSeconds = 3f;
        [SerializeField] private float weakSlowMo = 0.3f;
        [SerializeField] private float weakMaxSeconds = 6f;

        private enum Step { None, Reactor, Hold, WaitWeak, Weak, Done }

        private Step _step = Step.None;
        private float _stepAge;
        private Camera _camera;
        private GameSession _session;
        private TurretInput _input;
        private LevelDefinition _level;
        private ConvoyController _convoy;
        private DamageResolver _damage;
        private Vector3 _handBase = Vector3.one;

        [Inject]
        public void Construct(Camera camera, GameSession session, TurretInput input, LevelDefinition level,
            ConvoyController convoy, DamageResolver damage)
        {
            _camera = camera;
            _session = session;
            _input = input;
            _level = level;
            _convoy = convoy;
            _damage = damage;
        }

        public static bool IsDone => PlayerPrefs.GetInt(DoneKey, 0) == 1;

        private void Start()
        {
            if (hand != null) _handBase = hand.localScale;
            if (IsDone) { Finish(save: false); return; }
            _damage.ModuleDestroyed += OnDestroyed;
            _session.Finished += OnFinished;
            Go(Step.Reactor);
        }

        private void OnDestroy()
        {
            if (_damage != null) _damage.ModuleDestroyed -= OnDestroyed;
            if (_session != null) _session.Finished -= OnFinished;
        }

        private void OnDestroyed(ConvoyModule m, DamageCause cause)
        {
            if (m.Kind != ModuleKind.WeakPoint) return;
            if (_step == Step.Weak || _step == Step.WaitWeak) Finish(save: true);
        }

        private void OnFinished(GameResult _) => Finish(save: true);

        private void Go(Step step)
        {
            _step = step;
            _stepAge = 0f;
            root.gameObject.SetActive(step != Step.WaitWeak && step != Step.Done && step != Step.None);
            switch (step)
            {
                case Step.Reactor: SetIcon(0); Show("Stop the robot convoy\nbefore it reaches the <color=#3FD7FF>REACTOR</color>!", 0.55f); break;
                case Step.Hold: SetIcon(1); Show("<color=#FFD23F>HOLD</color> anywhere to shoot.\nDrag to aim!", 0.45f); break;
                case Step.WaitWeak: AudioService.Instance?.Play("ftue_step_done", 0.6f, 0f); break;
                case Step.Weak: AudioService.Instance?.Play("ftue_slowmo_in", 0.7f, 0f); SetIcon(2); Show("Hit the <color=#FFD23F>WEAK POINT</color>!\nIts blast damages neighbours", 0.25f); break;
            }
        }

        private void SetIcon(int i)
        {
            if (icon == null) return;
            var s = i < icons.Length ? icons[i] : null;
            icon.enabled = s != null;
            icon.sprite = s;
        }

        private void Show(string text, float dimAlpha)
        {
            AudioService.Instance?.Play("ftue_tooltip", 0.8f, 0f);
            tipText.text = text;
            dim.color = new Color(0.02f, 0.03f, 0.08f, dimAlpha);
            tip.localScale = Vector3.zero;
        }

        private void Finish(bool save)
        {
            if (save) PlayerPrefs.SetInt(DoneKey, 1);
            if (_step != Step.Done && _session != null && _session.State == GameState.Playing) Time.timeScale = 1f;
            _step = Step.Done;
            root.gameObject.SetActive(false);
            enabled = false;
        }

        private void Update()
        {
            if (_session.State != GameState.Playing) return;
            var dt = Time.unscaledDeltaTime;
            _stepAge += dt;
            RunStep();
            AnimateUi(dt);
        }

        private void RunStep()
        {
            switch (_step)
            {
                case Step.Reactor: ShowReactor(); break;
                case Step.Hold: ShowHold(); break;
                case Step.WaitWeak: WaitForWeak(); break;
                case Step.Weak: ShowWeak(); break;
            }
        }

        private void ShowReactor()
        {
            Time.timeScale = 0f;
            PointAt(_level.Reactor.position, new Vector2(-150f, 160f));
            if (_stepAge > introSeconds || (_stepAge > 0.6f && _input.IsHeld)) Go(Step.Hold);
        }

        private void ShowHold()
        {
            Time.timeScale = 0f;
            var screenMid = _camera.ViewportToWorldPoint(new Vector3(0.5f, 0.55f, 0f));
            PointAt(screenMid, new Vector2(0f, 260f), ring: false);
            if (_stepAge <= 0.3f || !_input.IsHeld) return;
            Time.timeScale = 1f;
            Go(Step.WaitWeak);
        }

        private void WaitForWeak()
        {
            var weak = WeakView();
            if (weak != null && IsOnScreen(weak.Position)) Go(Step.Weak);
        }

        private void ShowWeak()
        {
            var weak = WeakView();
            if (weak == null || _stepAge > weakMaxSeconds) { Finish(save: true); return; }
            Time.timeScale = weakSlowMo;
            PointAt(weak.Position, new Vector2(0f, 230f));
        }

        private ConvoyModuleView WeakView()
        {
            foreach (var v in _convoy.Views)
                if (v.IsAlive && v.gameObject.activeInHierarchy && v.Kind == ModuleKind.WeakPoint) return v;
            return null;
        }

        private bool IsOnScreen(Vector2 world)
        {
            var vp = _camera.WorldToViewportPoint(world);
            return vp.x > 0.08f && vp.x < 0.92f && vp.y > 0.1f && vp.y < 0.9f;
        }

        private void PointAt(Vector3 world, Vector2 tipOffset, bool ring = true)
        {
            var screen = _camera.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out var local);
            PlacePointer(local);
            PlaceRing(local, ring);
            PlaceTip(local + tipOffset);
        }

        private void PlacePointer(Vector2 local)
        {
            hand.anchoredPosition = local + new Vector2(40f, -70f);
            var useArrow = arrow != null && _step == Step.Reactor;
            hand.gameObject.SetActive(!useArrow);
            if (arrow == null) return;
            arrow.gameObject.SetActive(useArrow);
            arrow.anchoredPosition = local + new Vector2(0f, 150f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)) * 30f);
        }

        private void PlaceRing(Vector2 local, bool visible)
        {
            if (focusRing == null) return;
            focusRing.gameObject.SetActive(visible);
            focusRing.anchoredPosition = local;
        }

        private void PlaceTip(Vector2 p)
        {
            tip.sizeDelta = new Vector2(Mathf.Min(TipWidth, canvas.rect.width - TipMargin * 2f), tip.sizeDelta.y);
            var half = canvas.rect.size * 0.5f - tip.rect.size * 0.5f - new Vector2(TipMargin, 40f);
            tip.anchoredPosition = new Vector2(Mathf.Clamp(p.x, -half.x, half.x), Mathf.Clamp(p.y, -half.y, half.y));
        }

        private void AnimateUi(float dt)
        {
            if (!root.gameObject.activeSelf) return;
            root.alpha = Mathf.MoveTowards(root.alpha, 1f, dt * 4f);
            tip.localScale = Vector3.one * PopIn.BackOut(_stepAge / 0.3f);
            var press = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f));
            hand.localScale = _handBase * (1f - press * 0.12f);
            if (handImage != null && handDown != null) handImage.sprite = press > 0.7f ? handDown : handUp;
            if (focusRing != null) focusRing.localScale = Vector3.one * (1f + Mathf.Repeat(Time.unscaledTime, 1f) * 0.35f);
        }
    }
}

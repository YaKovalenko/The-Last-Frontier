using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    public class FeelSettings : MonoBehaviour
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
        [SerializeField] private float scorchWidth = 1.7f;
        [SerializeField] private int scorchOrder = 3;
        [SerializeField] private float wreckLife = 2.2f;
        [SerializeField] private float scorchLife = 4f;

        [Header("Tuning")]
        [SerializeField] private float killShake = 0.35f;
        [SerializeField] private float chainShake = 0.8f;
        [SerializeField] private float hitStop = 0.09f;
        [SerializeField] private float dangerFrom = 0.72f;
        [SerializeField] private float bannerTime = 1.3f;

        [Header("Abilities")]
        [SerializeField] private Sprite rocketSprite;
        [SerializeField] private float rocketWidth = 0.55f;
        [SerializeField] private Color boltColor = new Color(0.55f, 0.9f, 1f, 1f);
        [SerializeField] private Material boltMaterial;
        [SerializeField] private Sprite[] rocketExplosion = new Sprite[0];
        [SerializeField] private float rocketExplosionWidth = 1.6f;
        [SerializeField] private Sprite coinPop;
        [SerializeField] private Sprite shieldCap;

        public Transform Root => transform;
        public CameraShake Shake => shake;
        public FloatingText NumberPrefab => numberPrefab;
        public RectTransform Banner => banner;
        public TMP_Text BannerText => bannerText;
        public Image DangerVignette => dangerVignette;
        public Sprite[] ChargeFrames => chargeFrames;
        public float ChargeWidth => chargeWidth;
        public Sprite[] ReactorHitFrames => reactorHitFrames;
        public float ReactorHitWidth => reactorHitWidth;
        public float FrameRate => frameRate;
        public Sprite[] Scorches => scorches;
        public float ScorchWidth => scorchWidth;
        public int ScorchOrder => scorchOrder;
        public float WreckLife => wreckLife;
        public float ScorchLife => scorchLife;
        public float KillShake => killShake;
        public float ChainShake => chainShake;
        public float HitStop => hitStop;
        public float DangerFrom => dangerFrom;
        public float BannerTime => bannerTime;
        public Sprite RocketSprite => rocketSprite;
        public float RocketWidth => rocketWidth;
        public Color BoltColor => boltColor;
        public Material BoltMaterial => boltMaterial;
        public Sprite[] RocketExplosion => rocketExplosion;
        public float RocketExplosionWidth => rocketExplosionWidth;
        public Sprite CoinPop => coinPop;
        public Sprite ShieldCap => shieldCap;
    }
}

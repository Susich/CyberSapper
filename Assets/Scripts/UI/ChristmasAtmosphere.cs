using UnityEngine;
using UnityEngine.UI;

namespace Minesweeper.UI
{
    /// <summary>
    /// Управляет лёгкой новогодней атмосферой в теме «Мерри кристмас»:
    /// мягкий снегопад на фоне и плавное мерцание огоньков гирлянды.
    /// </summary>
    public class ChristmasAtmosphere : MonoBehaviour
    {
        [SerializeField] private RectTransform _snowContainer;
        [SerializeField] private Image[] _garlandImages;
        [SerializeField] private Image[] _frostCorners;

        private struct SnowFlakeState
        {
            public RectTransform Rect;
            public float FallSpeed;
            public float SwayAmp;
            public float SwayFreq;
            public float Phase;
            public float BaseX;
            public float SpinSpeed;
        }

        private SnowFlakeState[] _flakes;
        private float _halfW = 960f;
        private float _halfH = 540f;

        private void Awake()
        {
            InitFlakes();
        }

        private void OnEnable()
        {
            if (_flakes == null || _flakes.Length == 0)
            {
                InitFlakes();
            }
        }

        public void Configure(RectTransform snowContainer, Image[] garlandImages, Image[] frostCorners)
        {
            _snowContainer = snowContainer;
            _garlandImages = garlandImages;
            _frostCorners = frostCorners;
            InitFlakes();
        }

        private void InitFlakes()
        {
            if (_snowContainer == null) return;
            var rect = _snowContainer.rect;
            if (rect.width > 100f) _halfW = rect.width * 0.5f;
            if (rect.height > 100f) _halfH = rect.height * 0.5f;

            int count = _snowContainer.childCount;
            _flakes = new SnowFlakeState[count];
            for (int i = 0; i < count; i++)
            {
                var rt = _snowContainer.GetChild(i) as RectTransform;
                if (rt == null) continue;
                float seed = (i + 1) * 1.6180339f;
                float frac = seed - Mathf.Floor(seed);
                _flakes[i] = new SnowFlakeState
                {
                    Rect = rt,
                    FallSpeed = Mathf.Lerp(26f, 68f, frac),
                    SwayAmp = Mathf.Lerp(10f, 32f, ((i * 37) % 100) / 100f),
                    SwayFreq = Mathf.Lerp(0.6f, 1.7f, ((i * 53) % 100) / 100f),
                    Phase = i * 1.13f,
                    BaseX = rt.anchoredPosition.x,
                    SpinSpeed = Mathf.Lerp(-28f, 28f, ((i * 71) % 100) / 100f)
                };
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime;

            if (_flakes != null)
            {
                for (int i = 0; i < _flakes.Length; i++)
                {
                    var f = _flakes[i];
                    if (f.Rect == null) continue;

                    Vector2 pos = f.Rect.anchoredPosition;
                    pos.y -= f.FallSpeed * dt;
                    pos.x = f.BaseX + Mathf.Sin(t * f.SwayFreq + f.Phase) * f.SwayAmp;

                    if (pos.y < -_halfH - 36f)
                    {
                        pos.y = _halfH + 36f;
                    }

                    f.Rect.anchoredPosition = pos;
                    f.Rect.Rotate(0f, 0f, f.SpinSpeed * dt);
                }
            }

            // Мягкое тёплое мерцание гирлянды
            if (_garlandImages != null)
            {
                for (int i = 0; i < _garlandImages.Length; i++)
                {
                    var img = _garlandImages[i];
                    if (img == null) continue;
                    float twinkle = 0.90f + 0.10f * Mathf.Sin(t * 2.6f + i * 1.4f);
                    img.color = new Color(twinkle, twinkle, 0.98f + 0.02f * twinkle, 1f);
                }
            }

            // Лёгкий перелив инея по углам экрана
            if (_frostCorners != null)
            {
                for (int i = 0; i < _frostCorners.Length; i++)
                {
                    var img = _frostCorners[i];
                    if (img == null) continue;
                    float shimmer = 0.80f + 0.12f * Mathf.Sin(t * 0.9f + i * 1.1f);
                    Color c = img.color;
                    img.color = new Color(c.r, c.g, c.b, shimmer);
                }
            }
        }
    }
}

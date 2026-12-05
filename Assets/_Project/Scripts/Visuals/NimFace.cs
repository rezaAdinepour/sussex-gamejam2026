using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// Makes Nim feel alive. The eyes are two tiny child sprites on top of the body:
    /// they blink, look where Nim is going, go wide near anything that could poof Nim's current form,
    /// squint happily on good news, spin dizzy after a respawn, and get sleepy when you leave Nim alone.
    /// Other scripts can call <see cref="Show"/> to force an expression for a moment.
    /// </summary>
    public class NimFace : MonoBehaviour
    {
        public enum Expression { Neutral, Happy, Worried, Dizzy, Sleepy }

        [SerializeField] private SpriteRenderer _leftEye;
        [SerializeField] private SpriteRenderer _rightEye;

        [Header("Eye sprites")]
        [SerializeField] private Sprite _open;
        [SerializeField] private Sprite _closed;
        [SerializeField] private Sprite _happy;
        [SerializeField] private Sprite _wide;
        [SerializeField] private Sprite _dizzy;

        [Header("Behaviour")]
        [SerializeField] private Vector2 _blinkInterval = new Vector2(2f, 5f);
        [SerializeField] private float _blinkTime = 0.12f;
        [SerializeField] private float _worryRadius = 1.8f;
        [SerializeField] private float _sleepAfter = 8f;

        public Expression Current { get; private set; }
        /// <summary>True while Nim is dozing (NimVoice uses it for a sleepy line).</summary>
        public bool IsAsleep => Current == Expression.Sleepy;
        public float IdleTime => _idle;

        private PlayerController _controller;
        private PlayerElements _elements;
        private PlayerRespawn _respawn;
        private Vector3 _leftBase, _rightBase;
        private float _blinkTimer, _forcedTimer, _idle, _worryCheck;
        private Expression _forced;
        private bool _worried;
        private readonly Collider2D[] _nearby = new Collider2D[16];

        private const float Pixel = 1f / 16f;
        private static readonly ContactFilter2D NoFilter = new ContactFilter2D().NoFilter();

        private void Awake()
        {
            _controller = GetComponentInParent<PlayerController>();
            _elements = GetComponentInParent<PlayerElements>();
            _respawn = GetComponentInParent<PlayerRespawn>();
            if (_leftEye != null) _leftBase = _leftEye.transform.localPosition;
            if (_rightEye != null) _rightBase = _rightEye.transform.localPosition;
            _blinkTimer = Random.Range(_blinkInterval.x, _blinkInterval.y);
        }

        private void OnEnable()
        {
            CloudWisp.CollectedChanged += OnWisp;
            EndingTrigger.Reached += OnHome;
            if (_elements != null) _elements.PowerUnlocked += OnUnlocked;
            if (_respawn != null) _respawn.Respawned += OnRespawned;
        }

        private void OnDisable()
        {
            CloudWisp.CollectedChanged -= OnWisp;
            EndingTrigger.Reached -= OnHome;
            if (_elements != null) _elements.PowerUnlocked -= OnUnlocked;
            if (_respawn != null) _respawn.Respawned -= OnRespawned;
        }

        /// <summary>Hold an expression for a while (overrides the automatic ones).</summary>
        public void Show(Expression expression, float seconds)
        {
            _forced = expression;
            _forcedTimer = seconds;
            _idle = 0f;
        }

        private void OnWisp(int count) => Show(Expression.Happy, 1.2f);
        private void OnUnlocked(ElementType element) => Show(Expression.Happy, 1.6f);
        private void OnRespawned() => Show(Expression.Dizzy, 0.9f);
        private void OnHome() => Show(Expression.Happy, 9999f);

        private void Update()
        {
            if (_controller == null) return;
            Vector2 v = _controller.Velocity;

            // Idle → sleepy.
            bool still = v.sqrMagnitude < 0.01f && _controller.IsGrounded;
            _idle = still ? _idle + Time.deltaTime : 0f;

            // Worried when something nearby would poof the current form.
            _worryCheck -= Time.deltaTime;
            if (_worryCheck <= 0f)
            {
                _worryCheck = 0.15f;
                _worried = DangerNearby();
            }

            if (_forcedTimer > 0f) _forcedTimer -= Time.deltaTime;
            Current = _forcedTimer > 0f ? _forced
                : _worried ? Expression.Worried
                : _idle > _sleepAfter ? Expression.Sleepy
                : Expression.Neutral;

            // Blink (only with plain open eyes).
            _blinkTimer -= Time.deltaTime;
            if (_blinkTimer <= -_blinkTime) _blinkTimer = Random.Range(_blinkInterval.x, _blinkInterval.y);
            bool blinking = _blinkTimer <= 0f;

            Sprite eye;
            switch (Current)
            {
                case Expression.Happy:   eye = _happy; break;
                case Expression.Worried: eye = _wide; break;
                case Expression.Dizzy:   eye = _dizzy; break;
                case Expression.Sleepy:  eye = _closed; break;
                default:                 eye = blinking ? _closed : _open; break;
            }

            // Look where we're going: one pixel sideways while moving, up/down while jumping/falling.
            float lookX = Mathf.Abs(v.x) > 0.5f ? Mathf.Sign(v.x) * Pixel : _controller.FacingDirection * Pixel * 0.5f;
            float lookY = _controller.IsGrounded ? 0f : (v.y > 1f ? Pixel : v.y < -4f ? -Pixel : 0f);
            if (Current == Expression.Sleepy) lookY = -Pixel;
            var look = new Vector3(Mathf.Round(lookX / Pixel) * Pixel, lookY, 0f);

            Apply(_leftEye, _leftBase + look, eye);
            Apply(_rightEye, _rightBase + look, eye);
        }

        private static void Apply(SpriteRenderer r, Vector3 pos, Sprite sprite)
        {
            if (r == null) return;
            r.transform.localPosition = pos;
            if (sprite != null) r.sprite = sprite;
        }

        private bool DangerNearby()
        {
            ElementType form = _elements != null && _elements.Equipped != null ? _elements.Equipped.Element : ElementType.None;
            int n = Physics2D.OverlapCircle(transform.position, _worryRadius, NoFilter, _nearby);
            for (int i = 0; i < n; i++)
            {
                Hazard h = _nearby[i].GetComponent<Hazard>();
                if (h == null || !h.isActiveAndEnabled) continue;
                if (h.Kind == Hazard.HazardKind.Fall) continue; // the big fall zone is everywhere below; don't panic
                if (h.Harms(form)) return true;
            }
            return false;
        }
    }
}

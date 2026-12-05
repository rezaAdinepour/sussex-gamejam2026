using Cloudfall.Core;
using UnityEngine;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A platform that moves between its start position and start + offset.
    ///  • Driven:   a puzzle sets the target (e.g. a WaterBasin raises it as it fills).
    ///  • PingPong: moves back and forth by itself (Tide Pools floating stones).
    /// Needs a Rigidbody2D (set to Kinematic automatically) and a solid Collider2D on the Ground layer.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour, IMovingGround
    {
        public enum MoveMode { Driven, PingPong }

        [SerializeField] private MoveMode _mode = MoveMode.Driven;
        [Tooltip("End position relative to the start position (in tiles).")]
        [SerializeField] private Vector2 _offset = new Vector2(0f, 3f);
        [Tooltip("Movement speed in tiles per second.")]
        [SerializeField] private float _speed = 2f;
        [Tooltip("PingPong only: pause at each end, seconds.")]
        [SerializeField] private float _pauseAtEnds = 0.6f;
        [Tooltip("Where along the path it starts (0 = start, 1 = end).")]
        [SerializeField, Range(0f, 1f)] private float _startProgress;
        [Tooltip("Smooth start/stop (ease in-out) instead of constant speed.")]
        [SerializeField] private bool _ease = true;

        public Vector2 Velocity { get; private set; }
        public float Progress => _progress;

        private Rigidbody2D _rb;
        private Vector2 _origin;
        private float _progress;
        private float _target;
        private float _pauseTimer;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _origin = _rb.position;
            _progress = _target = _startProgress;
            _rb.position = Evaluate(_progress);
        }

        /// <summary>Driven mode: where the platform should go (0..1 along the path).</summary>
        public void SetTarget(float progress01) => _target = Mathf.Clamp01(progress01);

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            float length = Mathf.Max(0.001f, _offset.magnitude);

            if (_mode == MoveMode.PingPong)
            {
                if (_pauseTimer > 0f)
                {
                    _pauseTimer -= dt;
                }
                else if (Mathf.Approximately(_progress, _target))
                {
                    _target = _target >= 0.5f ? 0f : 1f;
                    _pauseTimer = _pauseAtEnds;
                }
            }

            if (_pauseTimer <= 0f || _mode == MoveMode.Driven)
                _progress = Mathf.MoveTowards(_progress, _target, _speed / length * dt);

            Vector2 next = Evaluate(_progress);
            Velocity = (next - _rb.position) / dt;
            _rb.MovePosition(next);
        }

        private Vector2 Evaluate(float t)
        {
            if (_ease) t = t * t * (3f - 2f * t); // smoothstep
            return _origin + _offset * t;
        }

        private void OnDrawGizmos()
        {
            Vector2 from = Application.isPlaying ? _origin : (Vector2)transform.position;
            Gizmos.color = new Color(0.45f, 0.7f, 0.8f);
            Gizmos.DrawLine(from, from + _offset);
            Gizmos.DrawWireSphere(from + _offset, 0.15f);
        }
    }
}

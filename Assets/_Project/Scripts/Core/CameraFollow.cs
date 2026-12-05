using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Smooth 2D camera follow with look-ahead in the facing direction, plus screen shake
    /// (call <c>Fx.Shake(amount)</c> from anywhere).
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        public static CameraFollow Instance { get; private set; }

        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _offset = new Vector2(0f, 1.5f);
        [SerializeField] private float _smoothTime = 0.15f;
        [Tooltip("How far the camera leads in the direction Nim is facing (tiles).")]
        [SerializeField] private float _lookAhead = 1.5f;
        [Tooltip("Multiplier for all screen shake (0 turns it off; good for an accessibility option).")]
        [SerializeField] private float _shakeScale = 1f;

        [Header("Limits (e.g. the vertical tower)")]
        [Tooltip("Keep the camera at a fixed X (the tower is exactly one screen wide).")]
        [SerializeField] private bool _lockX;
        [SerializeField] private float _lockedX;
        [Tooltip("Clamp the camera's Y between Min Y and Max Y.")]
        [SerializeField] private bool _clampY;
        [SerializeField] private float _minY;
        [SerializeField] private float _maxY = 100f;

        private PlayerController _player;
        private Vector3 _velocity;
        private Vector3 _basePosition;
        private float _look;
        private float _shakeAmount, _shakeTime, _shakeDuration;

        private void Awake() => Instance = this;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            if (_target == null)
            {
                PlayerController found = FindFirstObjectByType<PlayerController>();
                if (found != null) _target = found.transform;
            }
            _basePosition = transform.position;
            if (_target != null)
            {
                _player = _target.GetComponent<PlayerController>();
                _basePosition = Goal();
                transform.position = _basePosition;
            }
        }

        public void Shake(float amount, float duration)
        {
            // Strongest shake wins; a small bump doesn't cut a big one short.
            float remaining = _shakeDuration > 0f ? _shakeAmount * (_shakeTime / _shakeDuration) : 0f;
            if (amount * _shakeScale < remaining) return;
            _shakeAmount = amount * _shakeScale;
            _shakeDuration = _shakeTime = Mathf.Max(0.01f, duration);
        }

        private void LateUpdate()
        {
            if (_target != null)
            {
                float facing = _player != null ? _player.FacingDirection : 0f;
                _look = Mathf.MoveTowards(_look, facing * _lookAhead, 4f * Time.deltaTime);
                _basePosition = Vector3.SmoothDamp(_basePosition, Goal(), ref _velocity, _smoothTime);
            }

            Vector3 shake = Vector3.zero;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(_shakeTime / _shakeDuration);
                shake = (Vector3)(Random.insideUnitCircle * (_shakeAmount * k * k));
            }
            transform.position = _basePosition + shake;
        }

        private Vector3 Goal()
        {
            float x = _lockX ? _lockedX : _target.position.x + _offset.x + _look;
            float y = _target.position.y + _offset.y;
            if (_clampY) y = Mathf.Clamp(y, _minY, Mathf.Max(_minY, _maxY));
            return new Vector3(x, y, transform.position.z);
        }
    }
}

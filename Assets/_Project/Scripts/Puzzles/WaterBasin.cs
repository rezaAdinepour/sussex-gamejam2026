using System;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A stone basin that fills up when hit with Water. Linked platforms rise as it fills,
    /// so the player sees progress with every splash.
    ///
    /// Setup: Collider2D for the blob to hit (trigger or solid), a child "WaterLevel" sprite with
    /// its pivot at the bottom (it is scaled on Y from 0 → full), and the MovingPlatforms to drive.
    /// </summary>
    public class WaterBasin : MonoBehaviour, IWaterReactive, IPuzzleSignal
    {
        [SerializeField, Range(0.05f, 1f)] private float _fillPerHit = 0.25f;
        [Tooltip("How fast it drains per second (0 = never). Makes timing puzzles.")]
        [SerializeField] private float _drainPerSecond;
        [Tooltip("Once full, stay full forever (no draining).")]
        [SerializeField] private bool _lockWhenFull = true;

        [Header("Links")]
        [SerializeField] private Transform _waterLevelVisual;
        [SerializeField] private MovingPlatform[] _linkedPlatforms;
        [Tooltip("If true, platforms only move once the basin is completely full.")]
        [SerializeField] private bool _onlyMoveWhenFull;

        [Header("Events")]
        [SerializeField] private UnityEvent _onFilled;
        [SerializeField] private UnityEvent _onEmptied;
        [SerializeField] private UnityEvent<float> _onFillChanged;

        public float Fill01 => _fill;
        public bool IsFull => _fill >= 1f;

        // IPuzzleSignal: "on" while full (used by PuzzleLock).
        public bool IsSignalOn => _wasFull;
        public event Action SignalChanged;

        private float _fill;
        private float _shownFill;
        private bool _wasFull;
        private Vector3 _visualFullScale = Vector3.one;

        private void Awake()
        {
            if (_waterLevelVisual != null) _visualFullScale = _waterLevelVisual.localScale;
            ApplyVisual(0f);
            DrivePlatforms();
        }

        public void OnWatered(WaterHit hit)
        {
            if (_wasFull && _lockWhenFull) return;
            SetFill(_fill + _fillPerHit);
        }

        private void Update()
        {
            bool locked = _wasFull && _lockWhenFull;
            if (!locked && _drainPerSecond > 0f && _fill > 0f)
                SetFill(_fill - _drainPerSecond * Time.deltaTime);

            // Ease the visible level toward the real one so it "pours" in.
            _shownFill = Mathf.MoveTowards(_shownFill, _fill, 2f * Time.deltaTime);
            ApplyVisual(_shownFill);
        }

        private void SetFill(float value)
        {
            float old = _fill;
            bool wasSignal = _wasFull;
            _fill = Mathf.Clamp01(value);
            if (Mathf.Approximately(old, _fill)) return;
            UpdateFullState();
            if (wasSignal != _wasFull) SignalChanged?.Invoke();
        }

        private void UpdateFullState()
        {
            _onFillChanged?.Invoke(_fill);
            DrivePlatforms();

            if (!_wasFull && IsFull)
            {
                _wasFull = true;
                Fx.Sparkle((Vector2)transform.position + Vector2.up, Fx.WaterColor, 14);
                _onFilled?.Invoke();
            }
            else if (_wasFull && _fill <= 0f)
            {
                _wasFull = false;
                _onEmptied?.Invoke();
            }
            else if (_wasFull && !IsFull && !_lockWhenFull)
            {
                _wasFull = false;
            }
        }

        private void DrivePlatforms()
        {
            if (_linkedPlatforms == null) return;
            float target = _onlyMoveWhenFull ? (IsFull ? 1f : 0f) : _fill;
            foreach (MovingPlatform p in _linkedPlatforms)
                if (p != null) p.SetTarget(target);
        }

        private void ApplyVisual(float fill)
        {
            if (_waterLevelVisual == null) return;
            _waterLevelVisual.gameObject.SetActive(fill > 0.001f);
            _waterLevelVisual.localScale = new Vector3(_visualFullScale.x, _visualFullScale.y * fill, _visualFullScale.z);
        }
    }
}

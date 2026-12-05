using System;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A little windmill: each Air gust spins it up, and it slowly winds down. While spinning it
    /// drives linked MovingPlatforms (a lift rises with the spin, like a WaterBasin with wind).
    /// Counts as a puzzle signal while spinning fast enough.
    ///
    /// Setup: a Collider2D for the gust to hit, a child "Blades" sprite that rotates.
    /// </summary>
    public class Windmill : MonoBehaviour, IAirReactive, IPuzzleSignal
    {
        [SerializeField] private Transform _blades;
        [Tooltip("Spin added per gust (0..1).")]
        [SerializeField, Range(0.05f, 1f)] private float _spinPerGust = 0.4f;
        [Tooltip("Spin lost per second.")]
        [SerializeField] private float _spinDecay = 0.12f;
        [Tooltip("Blade speed at full spin, degrees per second.")]
        [SerializeField] private float _maxBladeSpeed = 720f;
        [Tooltip("Counts as 'on' for puzzles above this spin.")]
        [SerializeField, Range(0f, 1f)] private float _signalThreshold = 0.5f;

        [Header("Links")]
        [SerializeField] private MovingPlatform[] _linkedPlatforms;
        [Tooltip("If true, platforms jump to the end once over the threshold instead of following the spin.")]
        [SerializeField] private bool _thresholdOnly;

        [SerializeField] private UnityEvent _onStartedSpinning;
        [SerializeField] private UnityEvent _onStopped;

        public float Spin01 { get; private set; }
        public bool IsSignalOn { get; private set; }
        public event Action SignalChanged;

        public void OnGusted(AirHit hit)
        {
            // Blades turn the way the wind blows.
            _direction = hit.Direction.x >= 0f ? -1f : 1f;
            Spin01 = Mathf.Clamp01(Spin01 + _spinPerGust);
        }

        private float _direction = -1f;

        private void Update()
        {
            if (Spin01 > 0f) Spin01 = Mathf.Max(0f, Spin01 - _spinDecay * Time.deltaTime);

            if (_blades != null)
                _blades.Rotate(0f, 0f, _direction * _maxBladeSpeed * Spin01 * Time.deltaTime);

            bool on = Spin01 >= _signalThreshold;
            if (on != IsSignalOn)
            {
                IsSignalOn = on;
                if (on) _onStartedSpinning?.Invoke();
                else _onStopped?.Invoke();
                SignalChanged?.Invoke();
            }

            if (_linkedPlatforms == null) return;
            float target = _thresholdOnly ? (IsSignalOn ? 1f : 0f) : Spin01;
            foreach (MovingPlatform p in _linkedPlatforms) if (p != null) p.SetTarget(target);
        }
    }
}

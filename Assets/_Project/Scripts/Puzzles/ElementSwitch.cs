using System;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A rune stone that wakes up when hit by ONE specific element:
    /// Water (blob), Earth (stomp shockwave nearby), Fire (spark) or Air (gust).
    /// Wire several into a PuzzleLock. The Cloud Home finale uses four of them, one per element,
    /// to calm the storm and reunite Nim with its cloud family.
    ///
    /// Setup: a Collider2D (trigger or solid) + this script, with "Active Objects" (glowing rune)
    /// and "Inactive Objects" (dull rune).
    /// </summary>
    public class ElementSwitch : MonoBehaviour,
        IWaterReactive, IEarthReactive, IFireReactive, IAirReactive, IPuzzleSignal
    {
        [SerializeField] private ElementType _element = ElementType.Water;
        [Tooltip("Seconds it stays active (0 = forever).")]
        [SerializeField] private float _activeDuration;
        [SerializeField] private GameObject[] _activeObjects;
        [SerializeField] private GameObject[] _inactiveObjects;
        [SerializeField] private UnityEvent _onActivated;
        [SerializeField] private UnityEvent _onDeactivated;

        public ElementType Element => _element;
        public bool IsSignalOn { get; private set; }
        public event Action SignalChanged;

        private float _offTime;

        private void Awake() => SetActive(false, false);

        public void OnWatered(WaterHit hit) => Hit(ElementType.Water);
        public void OnStomped(EarthHit hit) => Hit(ElementType.Earth);
        public void OnIgnited(FireHit hit)  => Hit(ElementType.Fire);
        public void OnGusted(AirHit hit)    => Hit(ElementType.Air);

        private void Hit(ElementType element)
        {
            if (element != _element) return;
            _offTime = _activeDuration > 0f ? Time.time + _activeDuration : float.PositiveInfinity;
            if (!IsSignalOn) SetActive(true, true);
        }

        private void Update()
        {
            if (IsSignalOn && Time.time >= _offTime) SetActive(false, true);
        }

        private void SetActive(bool active, bool fireEvents)
        {
            IsSignalOn = active;
            ObjectToggle.SetAll(_activeObjects, active);
            ObjectToggle.SetAll(_inactiveObjects, !active);
            if (!fireEvents) return;
            if (active) { Fx.Sparkle((Vector2)transform.position + Vector2.up * 0.8f, Fx.ElementColor(_element), 18); Fx.Shake(0.06f, 0.1f); }
            if (active) _onActivated?.Invoke();
            else _onDeactivated?.Invoke();
            SignalChanged?.Invoke();
        }
    }
}

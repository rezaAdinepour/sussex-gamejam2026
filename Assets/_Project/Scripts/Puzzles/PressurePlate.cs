using System;
using System.Collections.Generic;
using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A floor plate pressed by Nim or a summoned StoneBlock. While pressed it drives linked
    /// MovingPlatforms (doors, gates, lifts) to their end position, and back when released.
    ///
    /// Classic Earth puzzle: the door only stays open while something sits on the plate, so Nim
    /// summons a stone block onto it and walks through.
    ///
    /// Setup: a trigger Collider2D on top of the plate, a child "PlateVisual" sprite that sinks when pressed.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PressurePlate : MonoBehaviour, IPuzzleSignal
    {
        public enum PlateActivator { Anything, PlayerOnly, StoneOnly }

        [SerializeField] private PlateActivator _activatedBy = PlateActivator.Anything;
        [Tooltip("Stay pressed forever after the first press.")]
        [SerializeField] private bool _latch;
        [Tooltip("Reverse the linked platforms (pressed = go back to start).")]
        [SerializeField] private bool _invert;

        [Header("Links")]
        [SerializeField] private MovingPlatform[] _linkedPlatforms;
        [SerializeField] private Transform _plateVisual;
        [Tooltip("How far the plate sinks when pressed (units; 0.125 = 2 px).")]
        [SerializeField] private float _pressDepth = 0.125f;

        [Header("Events")]
        [SerializeField] private UnityEvent _onPressed;
        [SerializeField] private UnityEvent _onReleased;

        public bool IsPressed { get; private set; }

        // IPuzzleSignal: "on" while pressed (used by PuzzleLock).
        public bool IsSignalOn => IsPressed;
        public event Action SignalChanged;

        private readonly HashSet<Rigidbody2D> _bodies = new HashSet<Rigidbody2D>();
        private Vector3 _visualStart;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake()
        {
            if (_plateVisual != null) _visualStart = _plateVisual.localPosition;
        }

        // Start (not Awake) so linked MovingPlatforms have finished their own Awake first.
        private void Start()
        {
            if (!IsPressed) Apply(false, true);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null && Accepts(rb) && _bodies.Add(rb)) Refresh();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null && _bodies.Remove(rb)) Refresh();
        }

        private void FixedUpdate()
        {
            // Bodies can be destroyed (crumbled blocks) or disabled without an exit callback.
            if (_bodies.RemoveWhere(b => b == null || !b.gameObject.activeInHierarchy) > 0) Refresh();
        }

        private bool Accepts(Rigidbody2D rb)
        {
            bool isPlayer = rb.GetComponent<PlayerController>() != null;
            bool isStone = rb.GetComponent<StoneBlock>() != null;
            switch (_activatedBy)
            {
                case PlateActivator.PlayerOnly: return isPlayer;
                case PlateActivator.StoneOnly:  return isStone;
                default:                   return isPlayer || isStone || rb.bodyType == RigidbodyType2D.Dynamic;
            }
        }

        private void Refresh()
        {
            bool pressed = _bodies.Count > 0 || (_latch && IsPressed);
            if (pressed != IsPressed) Apply(pressed, false);
        }

        private void Apply(bool pressed, bool silent)
        {
            IsPressed = pressed;

            float target = pressed != _invert ? 1f : 0f;
            if (_linkedPlatforms != null)
                foreach (MovingPlatform p in _linkedPlatforms)
                    if (p != null) p.SetTarget(target);

            if (_plateVisual != null)
                _plateVisual.localPosition = _visualStart + (pressed ? Vector3.down * _pressDepth : Vector3.zero);

            if (silent) return;
            if (pressed) _onPressed?.Invoke();
            else _onReleased?.Invoke();
            SignalChanged?.Invoke();
        }
    }
}

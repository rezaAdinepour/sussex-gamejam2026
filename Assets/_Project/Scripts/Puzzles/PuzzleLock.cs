using System.Collections.Generic;
using Cloudfall.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// Opens something when its inputs are solved: "light both braziers", "fill the basin AND
    /// press the plate", "activate all four element switches" (the Cloud Home finale).
    ///
    /// Inputs can be any component implementing IPuzzleSignal:
    /// Flame (lit), PressurePlate (pressed), WaterBasin (full), Windmill (spinning), ElementSwitch (active).
    /// Drives MovingPlatforms (doors, lifts), switches Updrafts and WindGusts, and fires events.
    /// </summary>
    public class PuzzleLock : MonoBehaviour
    {
        public enum Mode { All, Any }

        [Tooltip("Flames, plates, basins, windmills, element switches... (anything with IPuzzleSignal).")]
        [SerializeField] private MonoBehaviour[] _inputs;
        [SerializeField] private Mode _mode = Mode.All;
        [Tooltip("Once opened, never close again.")]
        [SerializeField] private bool _stayOpen = true;

        [Header("What it opens")]
        [SerializeField] private MovingPlatform[] _linkedPlatforms;
        [SerializeField] private Updraft[] _linkedUpdrafts;
        [Tooltip("Gust zones to switch OFF when opened (calm the wind).")]
        [SerializeField] private WindGust[] _windsToCalm;

        [Header("Events")]
        [SerializeField] private UnityEvent _onOpened;
        [SerializeField] private UnityEvent _onClosed;

        public bool IsOpen { get; private set; }

        private readonly List<IPuzzleSignal> _signals = new List<IPuzzleSignal>();

        private void Awake()
        {
            if (_inputs == null) return;
            foreach (MonoBehaviour mb in _inputs)
            {
                if (mb is IPuzzleSignal s) _signals.Add(s);
                else if (mb != null) Debug.LogWarning($"{mb.name} ({mb.GetType().Name}) is not a puzzle signal.", this);
            }
        }

        private void OnEnable()
        {
            foreach (IPuzzleSignal s in _signals) s.SignalChanged += OnSignalChanged;
        }

        private void OnDisable()
        {
            foreach (IPuzzleSignal s in _signals) s.SignalChanged -= OnSignalChanged;
        }

        // Start so inputs and platforms have finished Awake.
        private void Start() => Apply(IsSolved(), true);

        private void OnSignalChanged()
        {
            bool open = IsSolved() || (_stayOpen && IsOpen);
            if (open != IsOpen) Apply(open, false);
        }

        private bool IsSolved()
        {
            if (_signals.Count == 0) return false;
            foreach (IPuzzleSignal s in _signals)
            {
                if (_mode == Mode.Any && s.IsSignalOn) return true;
                if (_mode == Mode.All && !s.IsSignalOn) return false;
            }
            return _mode == Mode.All;
        }

        private void Apply(bool open, bool silent)
        {
            IsOpen = open;
            if (_linkedPlatforms != null)
                foreach (MovingPlatform p in _linkedPlatforms) if (p != null) p.SetTarget(open ? 1f : 0f);
            if (_linkedUpdrafts != null)
                foreach (Updraft u in _linkedUpdrafts) if (u != null) u.SetActive(open);
            if (_windsToCalm != null)
                foreach (WindGust w in _windsToCalm) if (w != null) w.SetEnabled(!open);

            if (silent) return;
            if (open) Fx.Shake(0.12f, 0.35f);
            if (open) _onOpened?.Invoke();
            else _onClosed?.Invoke();
        }

        private void OnValidate()
        {
            if (_inputs == null) return;
            foreach (MonoBehaviour mb in _inputs)
                if (mb != null && !(mb is IPuzzleSignal))
                    Debug.LogWarning($"PuzzleLock input '{mb.name}' ({mb.GetType().Name}) doesn't implement IPuzzleSignal.", this);
        }
    }
}

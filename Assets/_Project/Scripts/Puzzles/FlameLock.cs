using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// Opens something when ALL listed flames are lit ("light both braziers to open the temple door").
    /// Drives MovingPlatforms (doors, lifts), switches Updrafts on, and fires events.
    /// If flames go out again (water, Burn Duration) it closes again, unless "Stay Open" is ticked.
    /// </summary>
    public class FlameLock : MonoBehaviour
    {
        [SerializeField] private Flame[] _flames;
        [Tooltip("Once opened, never close again.")]
        [SerializeField] private bool _stayOpen = true;

        [Header("What it opens")]
        [SerializeField] private MovingPlatform[] _linkedPlatforms;
        [SerializeField] private Updraft[] _linkedUpdrafts;

        [Header("Events")]
        [SerializeField] private UnityEvent _onOpened;
        [SerializeField] private UnityEvent _onClosed;

        public bool IsOpen { get; private set; }

        private void OnEnable()
        {
            foreach (Flame f in _flames) if (f != null) f.LitChanged += OnFlameChanged;
        }

        private void OnDisable()
        {
            foreach (Flame f in _flames) if (f != null) f.LitChanged -= OnFlameChanged;
        }

        // Start so flames and platforms have run Awake first.
        private void Start() => Apply(AllLit(), true);

        private void OnFlameChanged(Flame _)
        {
            bool open = AllLit() || (_stayOpen && IsOpen);
            if (open != IsOpen) Apply(open, false);
        }

        private bool AllLit()
        {
            if (_flames == null || _flames.Length == 0) return false;
            foreach (Flame f in _flames)
                if (f == null || !f.IsLit) return false;
            return true;
        }

        private void Apply(bool open, bool silent)
        {
            IsOpen = open;
            if (_linkedPlatforms != null)
                foreach (MovingPlatform p in _linkedPlatforms) if (p != null) p.SetTarget(open ? 1f : 0f);
            if (_linkedUpdrafts != null)
                foreach (Updraft u in _linkedUpdrafts) if (u != null) u.SetActive(open);

            if (silent) return;
            if (open) _onOpened?.Invoke();
            else _onClosed?.Invoke();
        }
    }
}

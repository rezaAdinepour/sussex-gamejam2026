using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A fire that blocks the path (Ember Woods / Ember Peak). Water douses it.
    /// The Fire power will later re-light flames through <see cref="Ignite"/> (braziers, torches).
    ///
    /// Setup: a Collider2D for the blob to hit. Put the flame sprite and any Hazard / blocking
    /// collider on child objects listed in "Lit Objects": they are switched off when doused.
    /// </summary>
    public class Flame : MonoBehaviour, IWaterReactive
    {
        [SerializeField] private bool _startLit = true;
        [SerializeField] private int _waterNeeded = 1;
        [Tooltip("Objects active only while lit (flame sprite, light, Hazard, blocker).")]
        [SerializeField] private GameObject[] _litObjects;
        [Tooltip("Objects active only while out (smoke puff, charred log).")]
        [SerializeField] private GameObject[] _outObjects;

        [SerializeField] private UnityEvent _onDoused;
        [SerializeField] private UnityEvent _onIgnited;

        public bool IsLit { get; private set; }

        private int _waterReceived;

        private void Awake() => SetLit(_startLit, false);

        public void OnWatered(WaterHit hit)
        {
            if (!IsLit) return;
            _waterReceived++;
            if (_waterReceived >= _waterNeeded) Douse();
        }

        public void Douse()
        {
            if (!IsLit) return;
            SetLit(false, true);
        }

        public void Ignite()
        {
            if (IsLit) return;
            _waterReceived = 0;
            SetLit(true, true);
        }

        private void SetLit(bool lit, bool fireEvents)
        {
            IsLit = lit;
            foreach (GameObject go in _litObjects) if (go != null) go.SetActive(lit);
            foreach (GameObject go in _outObjects) if (go != null) go.SetActive(!lit);
            if (!fireEvents) return;
            if (lit) _onIgnited?.Invoke();
            else _onDoused?.Invoke();
        }
    }
}

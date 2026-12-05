using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A sideways wind zone (Windy Cliffs bridge). It blows in a rhythm: on for a while, then calm.
    /// Players time their steps between gusts.
    ///
    /// Wind is AIR: put a Hazard (Kind = Element, Element = Air) on a child in "Blowing Objects"
    /// and Fire-form Nim is blown out while the gust is on ("Fire and Air don't mix!").
    ///
    /// Setup: a trigger Collider2D covering the windy area + this script. Wind particles and the
    /// Air hazard go on children in "Blowing Objects".
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class WindGust : MonoBehaviour
    {
        [Tooltip("Push speed in tiles/s. Negative = blows left.")]
        [SerializeField] private float _windSpeed = -6f;
        [Tooltip("Always blowing (ignores the timings below).")]
        [SerializeField] private bool _constant;
        [SerializeField] private float _blowTime = 2f;
        [SerializeField] private float _calmTime = 2f;
        [Tooltip("Shift the rhythm so neighbouring gusts don't blow at the same time.")]
        [SerializeField] private float _startOffset;
        [Tooltip("Objects shown only while blowing (particles, Air hazard).")]
        [SerializeField] private GameObject[] _blowingObjects;

        public bool IsBlowing { get; private set; }

        private bool _enabled = true;
        private float _timer;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake()
        {
            _timer = _startOffset;
            SetBlowing(_constant || Phase());
        }

        /// <summary>Turn the whole wind zone on/off (e.g. calmed by a PuzzleLock).</summary>
        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (!enabled) SetBlowing(false);
        }

        private void Update()
        {
            if (!_enabled) return;
            _timer += Time.deltaTime;
            bool blow = _constant || Phase();
            if (blow != IsBlowing) SetBlowing(blow);
        }

        private bool Phase()
        {
            float cycle = Mathf.Max(0.01f, _blowTime + _calmTime);
            return Mathf.Repeat(_timer, cycle) < _blowTime;
        }

        private void SetBlowing(bool blowing)
        {
            IsBlowing = blowing;
            foreach (GameObject go in _blowingObjects) if (go != null) go.SetActive(blowing);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsBlowing) return;
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null) player.ApplyWind(_windSpeed);
        }

        private void OnDrawGizmos()
        {
            var col = GetComponent<Collider2D>();
            if (col == null) return;
            Bounds b = col.bounds;
            Gizmos.color = new Color(0.93f, 0.95f, 0.97f, 0.6f);
            float dir = Mathf.Sign(_windSpeed);
            for (float y = b.min.y + 0.25f; y < b.max.y; y += 0.5f)
            {
                Vector3 a = new Vector3(dir > 0 ? b.min.x : b.max.x, y);
                Vector3 c = new Vector3(dir > 0 ? b.max.x : b.min.x, y);
                Gizmos.DrawLine(a, c);
                Gizmos.DrawLine(c, c + new Vector3(-dir * 0.2f, 0.1f));
            }
        }
    }
}

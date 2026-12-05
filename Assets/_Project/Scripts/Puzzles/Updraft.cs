using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A column of rising warm air that lifts Nim (Ember Peak → Skyroot Isle, Windy Cliffs).
    /// Can start off and be switched on by a PuzzleLock ("lit braziers heat the air").
    ///
    /// Updrafts are AIR: add a Hazard (Kind = Element, Element = Air) on a child listed in
    /// "Active Objects" and Fire-form Nim gets blown out ("Fire and Air don't mix!").
    ///
    /// Setup: a tall trigger Collider2D (e.g. Box 2 × 8) + this script. Wind particles and the
    /// Air hazard go on children in "Active Objects".
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Updraft : MonoBehaviour
    {
        [SerializeField] private bool _activeOnStart = true;
        [Tooltip("Upward acceleration in tiles/s² (gravity is cancelled while inside).")]
        [SerializeField] private float _acceleration = 40f;
        [Tooltip("Max rise speed in tiles/s.")]
        [SerializeField] private float _maxRiseSpeed = 9f;
        [Tooltip("Objects shown only while the updraft blows (particles, Air hazard).")]
        [SerializeField] private GameObject[] _activeObjects;

        public bool IsActive { get; private set; }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake() => SetActive(_activeOnStart);

        public void SetActive(bool active)
        {
            IsActive = active;
            foreach (GameObject go in _activeObjects) if (go != null) go.SetActive(active);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsActive) return;
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null) player.ApplyLift(_acceleration, _maxRiseSpeed);
        }

        private void OnDrawGizmos()
        {
            var col = GetComponent<Collider2D>();
            if (col == null) return;
            Bounds b = col.bounds;
            Gizmos.color = new Color(0.93f, 0.95f, 0.97f, 0.6f);
            for (float x = b.min.x + 0.25f; x < b.max.x; x += 0.5f)
                Gizmos.DrawLine(new Vector3(x, b.min.y), new Vector3(x, b.max.y));
        }
    }
}

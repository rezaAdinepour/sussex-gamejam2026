using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Simple smooth 2D camera follow with look-ahead in the facing direction.
    /// Good enough for testing; swap for a Cinemachine camera later if you like.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _offset = new Vector2(0f, 1.5f);
        [SerializeField] private float _smoothTime = 0.15f;
        [Tooltip("How far the camera leads in the direction Nim is facing (tiles).")]
        [SerializeField] private float _lookAhead = 1.5f;

        private PlayerController _player;
        private Vector3 _velocity;
        private float _look;

        private void Start()
        {
            if (_target == null)
            {
                PlayerController found = FindFirstObjectByType<PlayerController>();
                if (found != null) _target = found.transform;
            }
            if (_target != null)
            {
                _player = _target.GetComponent<PlayerController>();
                transform.position = Goal();
            }
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            float facing = _player != null ? _player.FacingDirection : 0f;
            _look = Mathf.MoveTowards(_look, facing * _lookAhead, 4f * Time.deltaTime);
            transform.position = Vector3.SmoothDamp(transform.position, Goal(), ref _velocity, _smoothTime);
        }

        private Vector3 Goal() => new Vector3(
            _target.position.x + _offset.x + _look,
            _target.position.y + _offset.y,
            transform.position.z);
    }
}

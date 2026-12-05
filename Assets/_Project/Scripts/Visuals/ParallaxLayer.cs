using UnityEngine;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// Background layer that moves with the camera by a fraction, for depth.
    /// factor 1 = glued to the camera (infinitely far, e.g. the sky), 0 = moves like the level.
    /// Use a SpriteRenderer in Tiled draw mode with a wide size so it never runs out.
    /// Runs after the camera (execution order 100) so it doesn't jitter.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField] private Vector2 _factor = new Vector2(0.8f, 0.9f);
        [Tooltip("Constant sideways drift (units/second), e.g. slow clouds.")]
        [SerializeField] private float _drift;
        [Tooltip("Width of one texture tile in units: the drift wraps by this so it never runs out.")]
        [SerializeField] private float _wrapWidth = 16f;
        [SerializeField] private Transform _camera;

        private Vector3 _startPosition;
        private Vector3 _cameraStart;
        private float _driftOffset;

        private void Start()
        {
            if (_camera == null && Camera.main != null) _camera = Camera.main.transform;
            _startPosition = transform.position;
            if (_camera != null) _cameraStart = _camera.position;
        }

        private void LateUpdate()
        {
            if (_camera == null) return;
            if (_drift != 0f) _driftOffset = Mathf.Repeat(_driftOffset + _drift * Time.deltaTime, Mathf.Max(0.01f, _wrapWidth));
            Vector3 delta = _camera.position - _cameraStart;
            transform.position = new Vector3(
                _startPosition.x + delta.x * _factor.x + _driftOffset,
                _startPosition.y + delta.y * _factor.y,
                _startPosition.z);
        }
    }
}

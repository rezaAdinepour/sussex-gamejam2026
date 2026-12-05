using System;
using Cloudfall.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// Gives every region its own mood. As Nim walks right, it blends the sky colour, the horizon
    /// glow and the Global Light 2D (colour + brightness) between zones. Lit sprites (level,
    /// backgrounds) are tinted by the global light automatically, so one component re-colours the world.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class AtmosphereDirector : MonoBehaviour
    {
        [Serializable]
        public struct Zone
        {
            public string name;
            [Tooltip("World X (or Y when blending by height) where this zone starts.")]
            public float startX;
            public Color sky;
            public Color horizon;
            public Color light;
            public float lightIntensity;
        }

        [SerializeField] private Transform _target;
        [SerializeField] private Camera _camera;
        [SerializeField] private Light2D _globalLight;
        [Tooltip("Optional unlit gradient sprite at the bottom of the sky, tinted with the horizon colour.")]
        [SerializeField] private SpriteRenderer _horizonGlow;
        [Tooltip("Zones sorted left to right.")]
        [SerializeField] private Zone[] _zones;
        [Tooltip("Blend distance either side of each zone start (units).")]
        [SerializeField] private float _blend = 6f;
        [Tooltip("Blend zones by height (vertical levels like the tower) instead of by X.")]
        [SerializeField] private bool _useY;

        private void Start()
        {
            if (_target == null)
            {
                PlayerController p = FindFirstObjectByType<PlayerController>();
                if (p != null) _target = p.transform;
            }
            if (_camera == null) _camera = Camera.main;
        }

        private void LateUpdate()
        {
            if (_zones == null || _zones.Length == 0) return;
            Vector3 p = _target != null ? _target.position : (_camera != null ? _camera.transform.position : Vector3.zero);
            float x = _useY ? p.y : p.x;

            Zone z = _zones[0];
            Color sky = z.sky, horizon = z.horizon, light = z.light;
            float intensity = z.lightIntensity;
            for (int i = 1; i < _zones.Length; i++)
            {
                Zone next = _zones[i];
                float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(next.startX - _blend, next.startX + _blend, x));
                if (t <= 0f) break;
                sky = Color.Lerp(sky, next.sky, t);
                horizon = Color.Lerp(horizon, next.horizon, t);
                light = Color.Lerp(light, next.light, t);
                intensity = Mathf.Lerp(intensity, next.lightIntensity, t);
            }

            if (_camera != null) _camera.backgroundColor = sky;
            if (_horizonGlow != null) _horizonGlow.color = horizon;
            if (_globalLight != null)
            {
                _globalLight.color = light;
                _globalLight.intensity = intensity;
            }
        }
    }
}

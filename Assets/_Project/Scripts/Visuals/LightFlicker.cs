using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// Gentle, organic flicker for a URP Light 2D (flames, braziers, lava glow, glowing crystals).
    /// Uses Perlin noise so it wobbles smoothly instead of strobing.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class LightFlicker : MonoBehaviour
    {
        [Tooltip("How much the intensity wobbles (fraction of the base intensity).")]
        [SerializeField, Range(0f, 1f)] private float _intensityAmount = 0.2f;
        [Tooltip("How much the radius wobbles (fraction of the base radius).")]
        [SerializeField, Range(0f, 0.5f)] private float _radiusAmount = 0.06f;
        [SerializeField] private float _speed = 3f;

        private Light2D _light;
        private float _baseIntensity, _baseRadius, _seed;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _baseIntensity = _light.intensity;
            _baseRadius = _light.pointLightOuterRadius;
            _seed = Random.value * 100f;
        }

        private void Update()
        {
            float n = Mathf.PerlinNoise(_seed, Time.time * _speed) * 2f - 1f; // -1..1
            _light.intensity = _baseIntensity * (1f + n * _intensityAmount);
            _light.pointLightOuterRadius = _baseRadius * (1f + n * _radiusAmount);
        }
    }
}

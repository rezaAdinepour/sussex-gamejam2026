using System;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// The end of the game: Nim reaches its cloud family. Fires <see cref="Reached"/> once
    /// (EndingUI shows the ending card) and keeps a little celebration of sparkles going.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EndingTrigger : MonoBehaviour
    {
        public static event Action Reached;

        [SerializeField] private float _celebrateInterval = 0.35f;
        [SerializeField] private float _celebrateRadius = 4f;

        private bool _reached;
        private float _timer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Reached = null;

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_reached || other.GetComponentInParent<PlayerController>() == null) return;
            _reached = true;
            Fx.Shake(0.2f, 0.4f);
            Fx.Sparkle(transform.position, Fx.SandColor, 40, 6f);
            Reached?.Invoke();
        }

        private void Update()
        {
            if (!_reached) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = _celebrateInterval;
            Vector2 p = (Vector2)transform.position + UnityEngine.Random.insideUnitCircle * _celebrateRadius;
            Color[] colors = { Fx.WaterColor, Fx.NatureColor, Fx.FireColor, Fx.CloudColor, Fx.SandColor };
            Fx.Sparkle(p, colors[UnityEngine.Random.Range(0, colors.Length)], 16, 3f);
        }
    }
}

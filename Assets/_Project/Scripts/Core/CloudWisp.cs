using System;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Optional collectible: a little lost piece of Nim's cloud family, tucked into tricky spots.
    /// Bobs gently, sparkles when collected. WispCounterUI shows "found / total".
    /// Setup: trigger Collider2D + a child sprite (assign as Visual).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CloudWisp : MonoBehaviour
    {
        public static int Collected { get; private set; }
        public static event Action<int> CollectedChanged;

        [SerializeField] private Transform _visual;
        [SerializeField] private float _bobHeight = 0.12f;
        [SerializeField] private float _bobSpeed = 2.5f;

        private Vector3 _visualStart;
        private float _phase;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Collected = 0;
            CollectedChanged = null;
        }

        /// <summary>Called when a level (re)starts so a quick restart begins from zero.</summary>
        public static void ResetCount() => Collected = 0;

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;

        private void Awake()
        {
            if (_visual != null) _visualStart = _visual.localPosition;
            _phase = transform.position.x * 0.7f + transform.position.y * 0.3f;
        }

        private void Update()
        {
            if (_visual == null) return;
            _visual.localPosition = _visualStart + Vector3.up * (Mathf.Sin(Time.time * _bobSpeed + _phase) * _bobHeight);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null) return;
            Collected++;
            Fx.Sparkle(transform.position, Fx.CloudColor, 20, 3.5f);
            Fx.Poof(transform.position, Color.white, 6);
            CollectedChanged?.Invoke(Collected);
            gameObject.SetActive(false);
        }
    }
}

using Cloudfall.Core;
using System.Collections;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A tangle of thorn vines that blocks the path. A Fire spark burns it away, and the fire
    /// spreads to touching thorns, so one spark can clear a whole hedge.
    ///
    /// Setup: SpriteRenderer + solid BoxCollider2D (Ground layer). To make thorns sting, add a
    /// child trigger with Hazard (Kind = Fall, or Element + Harms All Forms).
    /// </summary>
    public class BurnableThorns : MonoBehaviour, IFireReactive
    {
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Seconds the thorns visibly burn before disappearing.")]
        [SerializeField] private float _burnTime = 0.4f;
        [Tooltip("Burning spreads to other thorns within this radius (tiles). 0 = no spreading.")]
        [SerializeField] private float _spreadRadius = 1.1f;
        [SerializeField] private Color _burningTint = new Color32(0xf0, 0x8a, 0x3c, 0xff);
        [Tooltip("Optional fire / ash effect.")]
        [SerializeField] private GameObject _burnEffect;
        [Tooltip("Seconds until the thorns grow back (0 = never).")]
        [SerializeField] private float _regrowAfter;
        [SerializeField] private UnityEvent _onBurned;

        public bool IsBurning { get; private set; }
        public bool IsGone { get; private set; }

        private Collider2D[] _colliders;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            if (_renderer == null) _renderer = GetComponentInChildren<SpriteRenderer>();
            if (_renderer != null) _baseColor = _renderer.color;
            _colliders = GetComponentsInChildren<Collider2D>();
        }

        public void OnIgnited(FireHit hit) => Ignite();

        public void Ignite()
        {
            if (IsBurning || IsGone) return;
            StartCoroutine(BurnRoutine());
        }

        private IEnumerator BurnRoutine()
        {
            IsBurning = true;
            if (_burnEffect != null) Instantiate(_burnEffect, transform.position, Quaternion.identity);
            Fx.Embers(transform.position, 10);

            float t = 0f;
            while (t < _burnTime)
            {
                t += Time.deltaTime;
                if (_renderer != null)
                    _renderer.color = Color.Lerp(_burningTint, new Color(0.2f, 0.15f, 0.12f, 0f), t / _burnTime);
                yield return null;
            }

            Spread();
            Fx.Poof(transform.position, new Color(0.3f, 0.26f, 0.24f), 8);
            SetPresent(false);
            IsBurning = false;
            IsGone = true;
            _onBurned?.Invoke();

            if (_regrowAfter > 0f)
            {
                yield return new WaitForSeconds(_regrowAfter);
                if (_renderer != null) _renderer.color = _baseColor;
                SetPresent(true);
                IsGone = false;
            }
        }

        private void Spread()
        {
            if (_spreadRadius <= 0f) return;
            foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, _spreadRadius))
            {
                BurnableThorns other = c.GetComponentInParent<BurnableThorns>();
                if (other != null && other != this) other.Ignite();
            }
        }

        private void SetPresent(bool present)
        {
            foreach (Collider2D c in _colliders) c.enabled = present;
            if (_renderer != null) _renderer.enabled = present;
        }
    }
}

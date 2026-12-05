using Cloudfall.Core;
using System.Collections;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A cracked stone block (floor or wall) that breaks under Nim's Earth stomp.
    /// Stomp ON it to fall through a floor, or land NEXT to it to smash a wall.
    ///
    /// Setup: SpriteRenderer + solid BoxCollider2D (1×1) on the Ground layer.
    /// Tip: line them up to make breakable floors and walls.
    /// </summary>
    public class CrackedBlock : MonoBehaviour, IEarthReactive
    {
        [SerializeField] private int _hitsNeeded = 1;
        [Tooltip("Optional: sprites for each damage stage (index 0 = after the first hit).")]
        [SerializeField] private Sprite[] _damageSprites;
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Optional debris / dust effect.")]
        [SerializeField] private GameObject _breakEffect;
        [Tooltip("Seconds until the block re-forms (0 = stays broken). Re-forming waits until nothing is inside.")]
        [SerializeField] private float _regrowAfter;
        [SerializeField] private UnityEvent _onBroken;
        [SerializeField] private UnityEvent _onRegrown;

        public bool IsBroken { get; private set; }

        private Collider2D[] _colliders;
        private Bounds _bounds;
        private Sprite _intactSprite;
        private int _hits;

        private void Awake()
        {
            if (_renderer == null) _renderer = GetComponentInChildren<SpriteRenderer>();
            if (_renderer != null) _intactSprite = _renderer.sprite;
            _colliders = GetComponentsInChildren<Collider2D>();
            _bounds = new Bounds(transform.position, Vector3.one);
            foreach (Collider2D c in _colliders) _bounds.Encapsulate(c.bounds);
        }

        public void OnStomped(EarthHit hit)
        {
            if (IsBroken) return;
            _hits++;
            if (_hits >= _hitsNeeded)
            {
                Break();
                return;
            }
            int stage = _hits - 1;
            if (_renderer != null && _damageSprites != null && stage < _damageSprites.Length && _damageSprites[stage] != null)
                _renderer.sprite = _damageSprites[stage];
        }

        public void Break()
        {
            if (IsBroken) return;
            IsBroken = true;
            SetSolid(false);
            if (_breakEffect != null) Instantiate(_breakEffect, transform.position, Quaternion.identity);
            Fx.Rubble(transform.position, null, 10);
            _onBroken?.Invoke();
            if (_regrowAfter > 0f) StartCoroutine(RegrowRoutine());
        }

        private IEnumerator RegrowRoutine()
        {
            yield return new WaitForSeconds(_regrowAfter);
            // Don't re-form on top of Nim or a stone block.
            while (IsOccupied()) yield return new WaitForSeconds(0.25f);

            _hits = 0;
            IsBroken = false;
            if (_renderer != null) _renderer.sprite = _intactSprite;
            SetSolid(true);
            _onRegrown?.Invoke();
        }

        private bool IsOccupied()
        {
            foreach (Collider2D c in Physics2D.OverlapBoxAll(_bounds.center, _bounds.size * 0.9f, 0f))
                if (!c.isTrigger) return true;
            return false;
        }

        private void SetSolid(bool solid)
        {
            foreach (Collider2D c in _colliders) c.enabled = solid;
            if (_renderer != null) _renderer.enabled = solid;
        }
    }
}

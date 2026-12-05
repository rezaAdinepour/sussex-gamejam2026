using Cloudfall.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Elements
{
    /// <summary>
    /// The glowing orb at the end of each shrine. Touching it gives Nim the element power.
    /// Needs a Collider2D set to "Is Trigger". The child "visual" bobs gently.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ElementOrb : MonoBehaviour
    {
        [SerializeField] private ElementType _element = ElementType.Water;
        [Tooltip("Child that bobs up and down (sprite + glow).")]
        [SerializeField] private Transform _visual;
        [SerializeField] private float _bobHeight = 0.15f;
        [SerializeField] private float _bobSpeed = 2f;
        [Tooltip("Optional effect spawned at the orb when collected.")]
        [SerializeField] private GameObject _collectEffect;
        [Tooltip("Hooks for designers: open a door, play a jingle, show a tutorial prompt...")]
        [SerializeField] private UnityEvent _onCollected;

        public ElementType Element => _element;

        private Vector3 _visualStart;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake()
        {
            if (_visual != null) _visualStart = _visual.localPosition;
        }

        private void Update()
        {
            if (_visual == null) return;
            _visual.localPosition = _visualStart + Vector3.up * (Mathf.Sin(Time.time * _bobSpeed) * _bobHeight);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerElements elements = other.GetComponentInParent<PlayerElements>();
            if (elements == null) return;

            elements.Unlock(_element);
            if (_collectEffect != null) Instantiate(_collectEffect, transform.position, Quaternion.identity);
            Fx.Sparkle(transform.position, Fx.ElementColor(_element), 30, 5f);
            Fx.Shake(0.15f, 0.25f);
            _onCollected?.Invoke();
            gameObject.SetActive(false);
        }
    }
}

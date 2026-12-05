using Cloudfall.Core;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// The water projectile fired by <see cref="WaterPower"/>. Flies in a soft arc,
    /// calls <see cref="IWaterReactive.OnWatered"/> on what it hits, then splashes.
    ///
    /// Prefab needs: Rigidbody2D (Dynamic), a trigger Collider2D (e.g. Circle r=0.2), SpriteRenderer.
    /// If no prefab is assigned on WaterPower, a placeholder blob is built at runtime.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class WaterBlob : MonoBehaviour
    {
        [SerializeField] private float _lifetime = 1.4f;
        [SerializeField] private float _gravityScale = 0.6f;
        [Tooltip("Optional splash effect spawned on impact.")]
        [SerializeField] private GameObject _splashEffect;

        private Rigidbody2D _rb;
        private GameObject _owner;
        private bool _done;

        public static int ActiveCount { get; private set; }

        // Keeps the counter correct when "Enter Play Mode Options" skips domain reload.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => ActiveCount = 0;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = _gravityScale;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.freezeRotation = true;
        }

        private void OnEnable() => ActiveCount++;
        private void OnDisable() => ActiveCount--;

        public void Launch(Vector2 velocity, GameObject owner)
        {
            _owner = owner;
            _rb.linearVelocity = velocity;
            Destroy(gameObject, _lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_done) return;
            if (_owner != null && other.transform.IsChildOf(_owner.transform)) return; // don't hit Nim

            IWaterReactive reactive = other.GetComponentInParent<IWaterReactive>();
            if (reactive != null)
            {
                Vector2 point = other.ClosestPoint(transform.position);
                reactive.OnWatered(new WaterHit(point, _rb.linearVelocity.normalized, _owner));
                Splash();
                return;
            }

            // Plain triggers (checkpoints, hazard volumes) don't stop the blob; solid things do.
            if (!other.isTrigger) Splash();
        }

        private void Splash()
        {
            _done = true;
            if (_splashEffect != null) Instantiate(_splashEffect, transform.position, Quaternion.identity);
            Fx.Splash(transform.position, 6);
            Destroy(gameObject);
        }

        /// <summary>Builds a simple 4x4-pixel water blob so the power works before art exists.</summary>
        public static WaterBlob CreatePlaceholder()
        {
            var go = new GameObject("WaterBlob (placeholder)");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderSprite;
            sr.sortingOrder = 10;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.15f;
            go.AddComponent<Rigidbody2D>();
            return go.AddComponent<WaterBlob>();
        }

        private static Sprite _placeholderSprite;
        private static Sprite PlaceholderSprite
        {
            get
            {
                if (_placeholderSprite != null) return _placeholderSprite;
                Color water = new Color32(0x73, 0xb4, 0xca, 0xff);
                Color light = new Color32(0xa9, 0xd6, 0xe3, 0xff);
                var tex = new Texture2D(4, 4) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                Color clear = Color.clear;
                Color[] px =
                {
                    clear, water, water, clear,
                    water, water, water, water,
                    water, water, light, water,
                    clear, water, water, clear,
                };
                tex.SetPixels(px);
                tex.Apply();
                _placeholderSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 16f);
                return _placeholderSprite;
            }
        }
    }
}

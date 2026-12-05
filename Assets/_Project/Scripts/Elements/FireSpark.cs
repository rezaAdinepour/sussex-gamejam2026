using Cloudfall.Core;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// The spark thrown by <see cref="FirePower"/>. Flies fast and almost straight, calls
    /// <see cref="IFireReactive.OnIgnited"/> on what it hits, and fizzles out in water.
    ///
    /// Prefab needs: Rigidbody2D (Dynamic), a trigger Collider2D (e.g. Circle r=0.15), SpriteRenderer.
    /// If no prefab is assigned on FirePower, a placeholder spark is built at runtime.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class FireSpark : MonoBehaviour
    {
        [SerializeField] private float _lifetime = 0.55f;
        [SerializeField] private float _gravityScale = 0.15f;
        [Tooltip("Optional effect when the spark hits something (embers).")]
        [SerializeField] private GameObject _hitEffect;
        [Tooltip("Optional effect when the spark lands in water (steam puff).")]
        [SerializeField] private GameObject _fizzleEffect;

        private Rigidbody2D _rb;
        private GameObject _owner;
        private bool _done;

        public static int ActiveCount { get; private set; }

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

            IFireReactive reactive = other.GetComponentInParent<IFireReactive>();
            if (reactive != null)
            {
                Vector2 point = other.ClosestPoint(transform.position);
                reactive.OnIgnited(new FireHit(point, _rb.linearVelocity.normalized, _owner));
                End(_hitEffect);
                return;
            }

            // Water puts sparks out.
            Hazard hazard = other.GetComponentInParent<Hazard>();
            if (hazard != null && hazard.Kind == Hazard.HazardKind.Element && hazard.Element == ElementType.Water)
            {
                End(_fizzleEffect);
                return;
            }

            if (!other.isTrigger) End(_hitEffect);
        }

        private void End(GameObject effect)
        {
            _done = true;
            if (effect != null) Instantiate(effect, transform.position, Quaternion.identity);
            Fx.Embers(transform.position, 6);
            Destroy(gameObject);
        }

        /// <summary>Builds a simple 3×3-pixel spark so the power works before art exists.</summary>
        public static FireSpark CreatePlaceholder()
        {
            var go = new GameObject("FireSpark (placeholder)");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderSprite;
            sr.sortingOrder = 10;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.12f;
            go.AddComponent<Rigidbody2D>();
            return go.AddComponent<FireSpark>();
        }

        private static Sprite _placeholderSprite;
        private static Sprite PlaceholderSprite
        {
            get
            {
                if (_placeholderSprite != null) return _placeholderSprite;
                Color fire = new Color32(0xf0, 0x8a, 0x3c, 0xff);
                Color core = new Color32(0xff, 0xd3, 0x6b, 0xff);
                Color clear = Color.clear;
                var tex = new Texture2D(3, 3) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                tex.SetPixels(new[]
                {
                    clear, fire, clear,
                    fire,  core, fire,
                    clear, fire, clear,
                });
                tex.Apply();
                _placeholderSprite = Sprite.Create(tex, new Rect(0, 0, 3, 3), new Vector2(0.5f, 0.5f), 16f);
                return _placeholderSprite;
            }
        }
    }
}

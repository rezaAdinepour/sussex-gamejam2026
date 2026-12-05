using System.Collections;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// The 1×1 stone block summoned by <see cref="EarthPower"/>. Solid, heavy, optionally pushable.
    /// Use it as a step, a weight on a PressurePlate, or a wall against wind.
    ///
    /// Prefab needs: Rigidbody2D, BoxCollider2D (1×1), SpriteRenderer, on the Ground layer.
    /// If no prefab is assigned on EarthPower, a placeholder block is built at runtime.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class StoneBlock : MonoBehaviour
    {
        [Tooltip("Can Nim push it sideways by walking into it?")]
        [SerializeField] private bool _pushable = true;
        [SerializeField] private float _mass = 4f;
        [Tooltip("Optional effect spawned when the block crumbles.")]
        [SerializeField] private GameObject _crumbleEffect;
        [Tooltip("Seconds for the 'rise out of the ground' pop.")]
        [SerializeField] private float _riseDuration = 0.12f;

        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.mass = _mass;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.constraints = _pushable
                ? RigidbodyConstraints2D.FreezeRotation
                : RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        }

        private void OnEnable() => StartCoroutine(Rise());

        /// <summary>Break the block (when a new one is summoned, or by puzzles).</summary>
        public void Crumble()
        {
            if (_crumbleEffect != null) Instantiate(_crumbleEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        private IEnumerator Rise()
        {
            Vector3 full = transform.localScale;
            float t = 0f;
            while (t < _riseDuration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _riseDuration);
                transform.localScale = new Vector3(full.x, full.y * Mathf.Lerp(0.3f, 1f, k), full.z);
                yield return null;
            }
            transform.localScale = full;
        }

        /// <summary>Builds a 16×16 placeholder stone block in the Earth palette.</summary>
        public static StoneBlock CreatePlaceholder(int layer)
        {
            var go = new GameObject("StoneBlock (placeholder)") { layer = layer };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderSprite;
            sr.sortingOrder = 5;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.98f, 0.98f);
            go.AddComponent<Rigidbody2D>();
            return go.AddComponent<StoneBlock>();
        }

        private static Sprite _placeholderSprite;
        private static Sprite PlaceholderSprite
        {
            get
            {
                if (_placeholderSprite != null) return _placeholderSprite;
                Color baseCol = new Color32(0x8a, 0x6f, 0x5a, 0xff);
                Color light = new Color32(0x9c, 0x82, 0x6c, 0xff);
                Color dark = new Color32(0x6f, 0x58, 0x48, 0xff);
                Color moss = new Color32(0xa2, 0xb1, 0x8a, 0xff);
                var tex = new Texture2D(16, 16) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    Color c = baseCol;
                    if (x == 0 || y == 0 || x == 15 || y == 15) c = dark;           // outline
                    else if (y >= 13) c = moss;                                       // mossy top
                    else if (x < 7 && y > 7) c = light;                               // highlight
                    else if (x > 9 && y < 5) c = dark;                                // shadow
                    tex.SetPixel(x, y, c);
                }
                tex.Apply();
                _placeholderSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
                return _placeholderSprite;
            }
        }
    }
}

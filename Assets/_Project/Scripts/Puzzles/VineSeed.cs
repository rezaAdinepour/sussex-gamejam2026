using System.Collections;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A seed pod that sprouts into a vine when watered. The vine is a list of child objects
    /// (stem pieces, leaf platforms) revealed bottom → top with a little "pop".
    ///
    /// Tip: make leaf pieces one-way platforms (BoxCollider2D "Used By Effector" + PlatformEffector2D)
    /// on the Ground layer so Nim can jump up through them and stand on top: a natural ladder.
    /// </summary>
    public class VineSeed : MonoBehaviour, IWaterReactive
    {
        [SerializeField] private int _waterNeeded = 1;
        [Tooltip("Vine pieces in grow order (bottom first). They start hidden.")]
        [SerializeField] private GameObject[] _vineParts;
        [SerializeField] private float _growInterval = 0.08f;
        [SerializeField] private float _popDuration = 0.12f;

        [Header("Seed look (optional)")]
        [SerializeField] private SpriteRenderer _seedRenderer;
        [SerializeField] private Sprite _sproutedSprite;

        [SerializeField] private UnityEvent _onGrown;

        public bool IsGrown { get; private set; }

        private int _waterReceived;

        private void Awake()
        {
            ObjectToggle.SetAll(_vineParts, false);
        }

        public void OnWatered(WaterHit hit)
        {
            if (IsGrown) return;
            _waterReceived++;
            StartCoroutine(Wiggle());
            if (_waterReceived >= _waterNeeded) Grow();
        }

        /// <summary>Grow immediately (also usable from UnityEvents or save data).</summary>
        public void Grow()
        {
            if (IsGrown) return;
            IsGrown = true;
            if (_seedRenderer != null && _sproutedSprite != null) _seedRenderer.sprite = _sproutedSprite;
            StartCoroutine(GrowRoutine());
        }

        private IEnumerator GrowRoutine()
        {
            foreach (GameObject part in _vineParts ?? new GameObject[0])
            {
                if (part == null) continue;
                part.SetActive(true);
                StartCoroutine(Pop(part.transform));
                Fx.Leaves(part.transform.position, 4);
                yield return new WaitForSeconds(_growInterval);
            }
            _onGrown?.Invoke();
        }

        private IEnumerator Pop(Transform t)
        {
            Vector3 full = t.localScale;
            float time = 0f;
            while (time < _popDuration)
            {
                time += Time.deltaTime;
                float k = Mathf.Clamp01(time / _popDuration);
                float overshoot = 1f + Mathf.Sin(k * Mathf.PI) * 0.25f; // grows a bit past full, then settles
                t.localScale = new Vector3(full.x * overshoot, full.y * k * overshoot, full.z);
                yield return null;
            }
            t.localScale = full;
        }

        private IEnumerator Wiggle()
        {
            Transform t = _seedRenderer != null ? _seedRenderer.transform : transform;
            Vector3 baseScale = t.localScale;
            t.localScale = new Vector3(baseScale.x * 1.2f, baseScale.y * 0.85f, baseScale.z);
            yield return new WaitForSeconds(0.08f);
            t.localScale = baseScale;
        }
    }
}

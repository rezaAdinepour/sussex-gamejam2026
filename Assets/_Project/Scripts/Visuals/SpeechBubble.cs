using System.Collections;
using TMPro;
using UnityEngine;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// A little world-space speech bubble that types its text out, sizes itself to fit, and fades.
    /// Point Follow at whoever is talking (Nim, a critter); the bubble floats above their head.
    /// Setup: a child SpriteRenderer (sliced rounded box) as Background and a TextMeshPro as Text.
    /// </summary>
    public class SpeechBubble : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private TextMeshPro _text;
        [SerializeField] private float _maxWidth = 6f;
        [SerializeField] private Vector2 _padding = new Vector2(0.5f, 0.35f);
        [SerializeField] private float _charsPerSecond = 40f;
        [SerializeField] private float _fadeTime = 0.25f;
        [Tooltip("Who is talking. The bubble follows them (it lives at the scene root so it isn't squashed, flipped or hidden with them).")]
        [SerializeField] private Transform _follow;
        [SerializeField] private Vector2 _offset = new Vector2(0f, 1.3f);
        [Tooltip("Keep the bubble inside these world X limits (e.g. the tower's walls).")]
        [SerializeField] private Vector2 _clampX = new Vector2(-10000f, 10000f);

        public bool IsShowing { get; private set; }

        private Coroutine _routine;
        private float _width;

        private void Awake()
        {
            SetAlpha(0f);
        }

        /// <summary>Say something. Replaces whatever is being said.</summary>
        public void Say(string line, float hold = 2.6f)
        {
            if (string.IsNullOrEmpty(line) || _text == null) return;
            if (!gameObject.activeInHierarchy) return;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Run(line, hold));
        }

        private void LateUpdate()
        {
            if (_follow == null) return;
            // Follow the speaker, but stay inside the clamp so it never goes off screen by a wall.
            Vector3 world = _follow.position + (Vector3)_offset;
            float half = _width * 0.5f;
            world.x = Mathf.Clamp(world.x, _clampX.x + half, Mathf.Max(_clampX.x + half, _clampX.y - half));
            world.z = 0f;
            transform.position = world;
        }

        private IEnumerator Run(string line, float hold)
        {
            IsShowing = true;
            _text.text = line;
            Vector2 size = _text.GetPreferredValues(line, _maxWidth, 0f);
            size.x = Mathf.Min(size.x, _maxWidth);
            _text.rectTransform.sizeDelta = size;
            _width = size.x + _padding.x * 2f;
            float height = size.y + _padding.y * 2f;
            if (_background != null)
            {
                _background.size = new Vector2(_width, height);
                _background.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            }
            _text.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);

            // Pop in, then type.
            _text.maxVisibleCharacters = 0;
            for (float t = 0f; t < 1f; t += Time.deltaTime / _fadeTime) { SetAlpha(t); yield return null; }
            SetAlpha(1f);
            int total = line.Length;
            for (float shown = 0f; shown < total; shown += Time.deltaTime * _charsPerSecond)
            {
                _text.maxVisibleCharacters = Mathf.CeilToInt(shown);
                yield return null;
            }
            _text.maxVisibleCharacters = 99999;

            yield return new WaitForSeconds(hold + total * 0.02f);
            for (float t = 1f; t > 0f; t -= Time.deltaTime / _fadeTime) { SetAlpha(t); yield return null; }
            SetAlpha(0f);
            IsShowing = false;
            _routine = null;
        }

        private void SetAlpha(float a)
        {
            if (_background != null) { Color c = _background.color; c.a = a; _background.color = c; }
            if (_text != null) _text.alpha = a;
        }
    }
}

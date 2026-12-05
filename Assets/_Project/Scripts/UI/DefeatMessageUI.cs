using System.Collections;
using Cloudfall.Player;
using TMPro;
using UnityEngine;

namespace Cloudfall.UI
{
    /// <summary>
    /// Shows Ben's respawn message ("Nim has turned to steam. Water and Fire don't mix!")
    /// in a soft fade-in/out banner.
    ///
    /// Setup: Canvas (Screen Space - Overlay) → a Panel with a CanvasGroup + this script,
    /// and a TextMeshPro - Text (UI) child assigned to "Text". Start with the panel's alpha at 0.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DefeatMessageUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [Tooltip("Auto-found in the scene if empty.")]
        [SerializeField] private PlayerRespawn _player;
        [SerializeField] private float _fadeIn = 0.15f;
        [SerializeField] private float _hold = 1.6f;
        [SerializeField] private float _fadeOut = 0.4f;

        private CanvasGroup _group;
        private Coroutine _routine;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.interactable = false;
            _group.blocksRaycasts = false;
            if (_player == null) _player = FindFirstObjectByType<PlayerRespawn>();
        }

        private void OnEnable()
        {
            if (_player != null) _player.Defeated += Show;
        }

        private void OnDisable()
        {
            if (_player != null) _player.Defeated -= Show;
        }

        public void Show(string message)
        {
            if (string.IsNullOrEmpty(message) || _text == null) return;
            _text.text = message;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            yield return Fade(_group.alpha, 1f, _fadeIn);
            yield return new WaitForSeconds(_hold);
            yield return Fade(1f, 0f, _fadeOut);
            _routine = null;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                _group.alpha = Mathf.Lerp(from, to, duration <= 0f ? 1f : t / duration);
                yield return null;
            }
            _group.alpha = to;
        }
    }
}

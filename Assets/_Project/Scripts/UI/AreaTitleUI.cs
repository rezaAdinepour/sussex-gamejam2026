using System.Collections;
using Cloudfall.Core;
using TMPro;
using UnityEngine;

namespace Cloudfall.UI
{
    /// <summary>Fades a title card in and out when Nim enters a new area (AreaTitleTrigger).</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class AreaTitleUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _subtitle;
        [SerializeField] private float _fade = 0.4f;
        [SerializeField] private float _hold = 2.2f;

        private CanvasGroup _group;
        private Coroutine _routine;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            AreaTitleTrigger.Entered += Show;
        }

        private void OnDestroy() => AreaTitleTrigger.Entered -= Show;

        private void Show(string title, string subtitle)
        {
            if (_title != null) _title.text = title;
            if (_subtitle != null) _subtitle.text = subtitle;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            for (float t = _group.alpha; t < 1f; t += Time.deltaTime / _fade) { _group.alpha = t; yield return null; }
            _group.alpha = 1f;
            yield return new WaitForSeconds(_hold);
            for (float t = 1f; t > 0f; t -= Time.deltaTime / _fade) { _group.alpha = t; yield return null; }
            _group.alpha = 0f;
            _routine = null;
        }
    }
}

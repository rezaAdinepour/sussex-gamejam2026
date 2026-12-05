using System.Collections;
using Cloudfall.Core;
using TMPro;
using UnityEngine;

namespace Cloudfall.UI
{
    /// <summary>Shows "☁ found / total" for CloudWisp collectibles (hidden if the scene has none).</summary>
    public class WispCounterUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private int _total;

        private void Start()
        {
            _total = FindObjectsByType<CloudWisp>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
            CloudWisp.CollectedChanged += Refresh;
            Refresh(CloudWisp.Collected);
        }

        private void OnDestroy() => CloudWisp.CollectedChanged -= Refresh;

        private void Refresh(int collected)
        {
            if (_text == null) return;
            _text.gameObject.SetActive(_total > 0);
            _text.text = $"Cloud wisps  {collected} / {_total}";
            if (collected > 0) StartCoroutine(Bump());
        }

        private IEnumerator Bump()
        {
            Transform t = _text.transform;
            t.localScale = Vector3.one * 1.25f;
            for (float k = 0f; k < 1f; k += Time.deltaTime * 5f)
            {
                t.localScale = Vector3.one * Mathf.Lerp(1.25f, 1f, k);
                yield return null;
            }
            t.localScale = Vector3.one;
        }
    }
}

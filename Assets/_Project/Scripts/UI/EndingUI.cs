using System.Collections;
using Cloudfall.Core;
using TMPro;
using UnityEngine;

namespace Cloudfall.UI
{
    /// <summary>The ending card, shown when Nim reaches its cloud family (EndingTrigger).</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class EndingUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _body;
        [SerializeField] private float _delay = 1f;
        [SerializeField] private float _fade = 1.2f;

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            EndingTrigger.Reached += OnReached;
        }

        private void OnDestroy() => EndingTrigger.Reached -= OnReached;

        private void OnReached() => StartCoroutine(Run());

        private IEnumerator Run()
        {
            int total = FindObjectsByType<CloudWisp>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            if (_body != null)
                _body.text = "Nim is home!\n<size=55%>Water, Earth, Fire and Air are balanced again,\n" +
                             $"and the storm cloud family is whole.\n\nCloud wisps found: {CloudWisp.Collected} / {total}\n" +
                             "Thanks for playing Cloudfall</size>";
            yield return new WaitForSeconds(_delay);
            for (float t = 0f; t < 1f; t += Time.deltaTime / _fade) { _group.alpha = t; yield return null; }
            _group.alpha = 1f;
        }
    }
}

using Cloudfall.Core;
using TMPro;
using UnityEngine;

namespace Cloudfall.UI
{
    /// <summary>
    /// Speedrun HUD: the running timer, the poof counter, and a split popup each time Nim enters a
    /// new area. The split is green when you beat your best split there and red when you're slower.
    /// </summary>
    public class RunHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text _timer;
        [SerializeField] private TMP_Text _poofs;
        [SerializeField] private TMP_Text _split;
        [SerializeField] private float _splitHold = 2.5f;

        private static readonly Color Faster = new Color32(0x2e, 0x9e, 0x4f, 0xff);
        private static readonly Color Slower = new Color32(0xd0, 0x50, 0x3c, 0xff);

        private RunStats _stats;
        private float _splitTimer;

        private void Start()
        {
            _stats = RunStats.Instance;
            if (_stats != null) _stats.SplitRecorded += OnSplit;
            if (_split != null) _split.alpha = 0f;
            gameObject.SetActive(_stats != null);
        }

        private void OnDestroy()
        {
            if (_stats != null) _stats.SplitRecorded -= OnSplit;
        }

        private void Update()
        {
            if (_stats == null) return;
            if (_timer != null)
            {
                _timer.text = RunStats.Format(_stats.Elapsed);
                _timer.color = _stats.Finished ? (Color)new Color32(0xf1, 0xd4, 0x92, 0xff) : Color.white;
            }
            if (_poofs != null) _poofs.text = _stats.Poofs == 1 ? "1 poof" : $"{_stats.Poofs} poofs";

            if (_split != null && _splitTimer > 0f)
            {
                _splitTimer -= Time.deltaTime;
                _split.alpha = Mathf.Clamp01(_splitTimer / 0.5f);
            }
        }

        private void OnSplit(string area, float time, float? delta)
        {
            if (_split == null) return;
            string d = delta.HasValue
                ? $"  <color=#{ColorUtility.ToHtmlStringRGB(delta.Value <= 0f ? Faster : Slower)}>{RunStats.FormatDelta(delta.Value)}</color>"
                : "";
            _split.text = $"{area}  {RunStats.Format(time)}{d}";
            _split.alpha = 1f;
            _splitTimer = _splitHold;
        }
    }
}

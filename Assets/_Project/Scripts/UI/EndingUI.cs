using System.Collections;
using System.Text;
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
            // Wait first, so RunStats has finished the run (its handler may run after ours).
            yield return new WaitForSeconds(_delay);
            if (_body != null) _body.text = BuildText();
            for (float t = 0f; t < 1f; t += Time.deltaTime / _fade) { _group.alpha = t; yield return null; }
            _group.alpha = 1f;
        }

        private static string BuildText()
        {
            const string gold = "#f1d492", soft = "#c9d3e6", good = "#7fd68a";
            int total = FindObjectsByType<CloudWisp>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            var sb = new StringBuilder();
            sb.Append("Nim is home!\n<size=42%>");
            sb.Append($"<color={soft}>Water, Earth, Fire and Air are balanced again,\nand the storm cloud family is whole.</color>\n\n");

            RunStats stats = RunStats.Instance;
            if (stats == null)
            {
                sb.Append($"Cloud wisps found: {CloudWisp.Collected} / {total}\n\nThanks for playing Cloudfall</size>");
                return sb.ToString();
            }

            sb.Append($"<size=150%><color={gold}>{stats.RankName}</color></size>\n");
            sb.Append($"Time {RunStats.Format(stats.Elapsed)}    ·    {stats.Poofs} poofs    ·    {CloudWisp.Collected}/{total} wisps\n");
            sb.Append(stats.NewRecord
                ? $"<color={good}>NEW PERSONAL BEST!</color>\n\n"
                : $"<color={soft}>Best {RunStats.Format(stats.BestTime)}</color>\n\n");

            sb.Append(Goal(stats.BeatPar, $"Finish under {RunStats.Format(stats.ParTime)}"));
            sb.Append(Goal(stats.CalmClimber, $"{stats.ParPoofs} poofs or fewer"));
            sb.Append(Goal(stats.AllWisps, "Find every cloud wisp"));

            sb.Append($"\n<color={gold}>Top climbs</color>\n");
            for (int i = 0; i < stats.Leaderboard.Count; i++)
            {
                RunStats.Entry e = stats.Leaderboard[i];
                bool thisRun = Mathf.Approximately(e.time, stats.Elapsed);
                string row = $"{i + 1}.  {RunStats.Format(e.time)}   {e.poofs} poofs   {e.wisps} wisps   {e.date}";
                sb.Append(thisRun ? $"<color={gold}>{row}  ← you</color>\n" : $"{row}\n");
            }
            sb.Append($"\n<color={soft}>Press R to climb again · Thanks for playing Cloudfall</color></size>");
            return sb.ToString();
        }

        private static string Goal(bool done, string label) =>
            done ? $"<color=#7fd68a>[+] {label}</color>\n" : $"<color=#8a8fa3>[  ] {label}</color>\n";
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using Cloudfall.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Cloudfall.Core
{
    /// <summary>
    /// The competitive layer: a speedrun timer (starts when Nim first moves, stops at the ending),
    /// poof (defeat) counter, splits at every area title with the difference to your best split,
    /// best time, a local top-5 leaderboard, a rank, and quick restart (R / gamepad Select).
    /// Everything is saved with PlayerPrefs per level id.
    /// </summary>
    public class RunStats : MonoBehaviour
    {
        public static RunStats Instance { get; private set; }

        [Serializable]
        public struct Entry
        {
            public float time;
            public int poofs;
            public int wisps;
            public string date;
        }

        [SerializeField] private string _levelId = "tower";
        [Tooltip("Finish under this time (seconds) for a star.")]
        [SerializeField] private float _parTime = 300f;
        [Tooltip("Finish with this many poofs or fewer for a star.")]
        [SerializeField] private int _parPoofs = 10;
        [SerializeField] private int _leaderboardSize = 5;

        public float Elapsed { get; private set; }
        public int Poofs { get; private set; }
        public bool Running { get; private set; }
        public bool Finished { get; private set; }
        public bool NewRecord { get; private set; }
        public float BestTime { get; private set; } = -1f;
        public float ParTime => _parTime;
        public int ParPoofs => _parPoofs;
        public int WispsTotal { get; private set; }
        public IReadOnlyList<Entry> Leaderboard => _leaderboard;

        /// <summary>(area title, split time, difference to best split or null the first time).</summary>
        public event Action<string, float, float?> SplitRecorded;
        public event Action RunFinished;

        private readonly List<Entry> _leaderboard = new List<Entry>();
        private PlayerController _player;
        private PlayerRespawn _respawn;

        private string Key(string suffix) => $"cloudfall.{_levelId}.{suffix}";

        private void Awake()
        {
            Instance = this;
            CloudWisp.ResetCount();
            BestTime = PlayerPrefs.GetFloat(Key("best"), -1f);
            LoadLeaderboard();
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerController>();
            _respawn = _player != null ? _player.GetComponent<PlayerRespawn>() : null;
            if (_respawn != null) _respawn.Defeated += OnDefeated;
            AreaTitleTrigger.Entered += OnArea;
            EndingTrigger.Reached += OnFinished;
            WispsTotal = FindObjectsByType<CloudWisp>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_respawn != null) _respawn.Defeated -= OnDefeated;
            AreaTitleTrigger.Entered -= OnArea;
            EndingTrigger.Reached -= OnFinished;
        }

        private void Update()
        {
            if (!Running && !Finished && _player != null && _player.Velocity.sqrMagnitude > 0.01f) Running = true;
            if (Running) Elapsed += Time.deltaTime;
            if (RestartPressed()) Restart();
        }

        public void Restart()
        {
            int index = SceneManager.GetActiveScene().buildIndex;
            if (index >= 0) SceneManager.LoadScene(index);
            else Debug.Log("Quick restart needs this scene in File → Build Profiles (the tower builder adds it).");
        }

        private static bool RestartPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            Gamepad gp = Gamepad.current;
            return (kb != null && kb.rKey.wasPressedThisFrame) || (gp != null && gp.selectButton.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.R);
#endif
        }

        private void OnDefeated(string message)
        {
            if (!Finished) Poofs++;
        }

        private void OnArea(string title, string subtitle)
        {
            if (Finished || Elapsed < 0.5f) return; // the opening title isn't a split
            string key = Key("split." + title);
            float best = PlayerPrefs.GetFloat(key, -1f);
            float? delta = best > 0f ? Elapsed - best : (float?)null;
            if (best < 0f || Elapsed < best) PlayerPrefs.SetFloat(key, Elapsed);
            SplitRecorded?.Invoke(title, Elapsed, delta);
        }

        private void OnFinished()
        {
            if (Finished) return;
            Finished = true;
            Running = false;

            NewRecord = BestTime < 0f || Elapsed < BestTime;
            if (NewRecord)
            {
                BestTime = Elapsed;
                PlayerPrefs.SetFloat(Key("best"), Elapsed);
            }

            _leaderboard.Add(new Entry
            {
                time = Elapsed, poofs = Poofs, wisps = CloudWisp.Collected,
                date = DateTime.Now.ToString("d MMM", CultureInfo.InvariantCulture)
            });
            _leaderboard.Sort((a, b) => a.time.CompareTo(b.time));
            if (_leaderboard.Count > _leaderboardSize) _leaderboard.RemoveRange(_leaderboardSize, _leaderboard.Count - _leaderboardSize);
            SaveLeaderboard();
            PlayerPrefs.Save();
            RunFinished?.Invoke();
        }

        // ------------------------------------------------------------------ Rank

        public bool BeatPar => Elapsed <= _parTime;
        public bool CalmClimber => Poofs <= _parPoofs;
        public bool AllWisps => WispsTotal > 0 && CloudWisp.Collected >= WispsTotal;
        public int Stars => (BeatPar ? 1 : 0) + (CalmClimber ? 1 : 0) + (AllWisps ? 1 : 0);

        public string RankName
        {
            get
            {
                switch (Stars)
                {
                    case 3:  return "Cloud Champion";
                    case 2:  return "Storm Climber";
                    case 1:  return "Brave Drizzle";
                    default: return "Little Puff";
                }
            }
        }

        // ------------------------------------------------------------------ Save data

        private void LoadLeaderboard()
        {
            _leaderboard.Clear();
            string raw = PlayerPrefs.GetString(Key("top"), "");
            foreach (string row in raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] f = row.Split('|');
                if (f.Length < 4) continue;
                if (!float.TryParse(f[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float t)) continue;
                int.TryParse(f[1], out int poofs);
                int.TryParse(f[2], out int wisps);
                _leaderboard.Add(new Entry { time = t, poofs = poofs, wisps = wisps, date = f[3] });
            }
        }

        private void SaveLeaderboard()
        {
            var rows = new List<string>();
            foreach (Entry e in _leaderboard)
                rows.Add(string.Join("|", e.time.ToString("R", CultureInfo.InvariantCulture), e.poofs, e.wisps, e.date));
            PlayerPrefs.SetString(Key("top"), string.Join(";", rows));
        }

        /// <summary>m:ss.cc</summary>
        public static string Format(float seconds)
        {
            if (seconds < 0f) seconds = 0f;
            int m = (int)(seconds / 60f);
            float s = seconds - m * 60f;
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00.00}", m, s);
        }

        public static string FormatDelta(float delta) =>
            (delta < 0f ? "-" : "+") + Math.Abs(delta).ToString("0.00", CultureInfo.InvariantCulture);
    }
}

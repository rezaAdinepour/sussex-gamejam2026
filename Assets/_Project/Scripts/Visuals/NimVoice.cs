using System.Collections.Generic;
using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// Nim's inner voice: short, warm thoughts in a speech bubble at the moments that matter.
    /// Arriving somewhere new, gaining a power, finding a wisp, getting back up after a poof,
    /// dozing off when left alone, and finally seeing the family again.
    /// Edit the lines below freely; they're the heart of the game's personality.
    /// </summary>
    public class NimVoice : MonoBehaviour
    {
        [SerializeField] private SpeechBubble _bubble;
        [Tooltip("Chance Nim comments after a poof (it always does on milestones).")]
        [SerializeField, Range(0f, 1f)] private float _respawnChatter = 0.35f;
        [SerializeField] private float _minGap = 4f;

        // ------------------------------------------------------------------ Lines

        private static readonly Dictionary<string, string[]> AreaLines = new Dictionary<string, string[]>
        {
            { "Cloudfall",        new[] { "Ow... where am I?", "The sky is SO far up. Mum? Dad?", "Okay. Up it is." } },
            { "Power 1 · Water",  new[] { "Something's glowing up there..." } },
            { "Level 1",          new[] { "That fire's in the way. Good thing I'm a bit of a raincloud." } },
            { "Power 2 · Earth",  new[] { "It's getting dusty. And heavy." } },
            { "Level 2",          new[] { "Mud. Lots of mud. Careful, Nim." } },
            { "Power 3 · Fire",   new[] { "It's warm here. Like a hug that's a bit too tight." } },
            { "Level 3",          new[] { "Lava. Sure. Why not." } },
            { "Power 4 · Air",    new[] { "I can feel the wind! I'm close!" } },
            { "Level 4",          new[] { "The storm... that's where I came from.", "I can hear thunder. It sounds like home." } },
        };

        private static readonly Dictionary<ElementType, string[]> UnlockLines = new Dictionary<ElementType, string[]>
        {
            { ElementType.Water, new[] { "Whoa! I'm all splashy now!", "I remember this! I used to be rain!" } },
            { ElementType.Earth, new[] { "I feel... solid. Like a little boulder!", "Stomp stomp! Ha!" } },
            { ElementType.Fire,  new[] { "Ooh, warm! I'm a tiny sunset!", "Hot hot hot! But nice hot." } },
            { ElementType.Air,   new[] { "I'm light as a breeze!", "This is it! This is how clouds fly!" } },
        };

        private static readonly string[] WispLines =
        {
            "A little cloud! Come with me!", "Hello, tiny! Let's go home together.", "Another one! The family's getting bigger.",
            "Found you!", "You were hiding! Clever wisp.",
        };

        private static readonly string[] RespawnLines =
        {
            "Okay. Again.", "That didn't count.", "Shake it off, Nim.", "I'm fine! Totally fine.", "One more try...",
            "Ouch. Noted.", "Mum would say: try again, little one.",
        };

        private static readonly Dictionary<int, string> PoofMilestones = new Dictionary<int, string>
        {
            { 5,  "Deep breath. I can do this." },
            { 10, "Clouds don't give up. Clouds just... drift a bit." },
            { 20, "I'm getting really good at reforming!" },
            { 40, "Whoever built this tower, I have notes." },
        };

        private static readonly string[] SleepyLines = { "*yawn*", "Zzz...", "Just a little cloud nap..." };

        private const string HomeLine = "Mum! Dad! I'm HOME!";

        // ------------------------------------------------------------------

        private PlayerRespawn _respawn;
        private PlayerElements _elements;
        private NimFace _face;
        private float _lastSpoke = -100f;
        private int _poofs;
        private bool _saidSleepy;
        private readonly Queue<string> _queue = new Queue<string>();

        private void Awake()
        {
            _respawn = GetComponent<PlayerRespawn>();
            _elements = GetComponent<PlayerElements>();
            _face = GetComponentInChildren<NimFace>();
        }

        private void OnEnable()
        {
            AreaTitleTrigger.Entered += OnArea;
            CloudWisp.CollectedChanged += OnWisp;
            EndingTrigger.Reached += OnHome;
            if (_elements != null) _elements.PowerUnlocked += OnUnlocked;
            if (_respawn != null) { _respawn.Respawned += OnRespawned; _respawn.Defeated += OnDefeated; }
        }

        private void OnDisable()
        {
            AreaTitleTrigger.Entered -= OnArea;
            CloudWisp.CollectedChanged -= OnWisp;
            EndingTrigger.Reached -= OnHome;
            if (_elements != null) _elements.PowerUnlocked -= OnUnlocked;
            if (_respawn != null) { _respawn.Respawned -= OnRespawned; _respawn.Defeated -= OnDefeated; }
        }

        private void Update()
        {
            // Speak queued lines one at a time.
            if (_queue.Count > 0 && _bubble != null && !_bubble.IsShowing) Speak(_queue.Dequeue(), true);

            // Doze off.
            if (_face != null)
            {
                if (_face.IsAsleep && !_saidSleepy) { _saidSleepy = true; Say(Pick(SleepyLines)); }
                else if (!_face.IsAsleep) _saidSleepy = false;
            }
        }

        /// <summary>Say a line now (or queue it if Nim is mid-sentence).</summary>
        public void Say(string line, bool queueIfBusy = false)
        {
            if (string.IsNullOrEmpty(line) || _bubble == null) return;
            if (_bubble.IsShowing)
            {
                if (queueIfBusy && _queue.Count < 3) _queue.Enqueue(line);
                return;
            }
            Speak(line, true);
        }

        private void Speak(string line, bool force)
        {
            if (!force && Time.time - _lastSpoke < _minGap) return;
            _lastSpoke = Time.time;
            _bubble.Say(line);
        }

        private void OnArea(string title, string subtitle)
        {
            if (!AreaLines.TryGetValue(title, out string[] lines)) return;
            foreach (string l in lines) Say(l, queueIfBusy: true);
        }

        private void OnUnlocked(ElementType element)
        {
            if (UnlockLines.TryGetValue(element, out string[] lines))
            {
                _queue.Clear();
                Say(Pick(lines), queueIfBusy: true);
            }
        }

        private void OnWisp(int count) => Say(Pick(WispLines));

        private void OnDefeated(string message) => _poofs++;

        private void OnRespawned()
        {
            if (PoofMilestones.TryGetValue(_poofs, out string milestone)) { Say(milestone); return; }
            if (Random.value < _respawnChatter) Say(Pick(RespawnLines));
        }

        private void OnHome()
        {
            _queue.Clear();
            if (_bubble != null) _bubble.Say(HomeLine, 6f);
        }

        private static string Pick(string[] lines) => lines[Random.Range(0, lines.Length)];
    }
}

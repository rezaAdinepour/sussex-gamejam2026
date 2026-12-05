using System;
using System.Collections;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// Anything that burns: a fire blocking the path, a brazier, a torch.
    ///  • Water douses it.   • A Fire spark lights it.   • An Air gust blows it out.
    /// Untick "Start Lit" for braziers/torches the player must light. Use with PuzzleLock to open doors
    /// when several braziers are lit. "Burn Duration" makes lit flames go out again (timing puzzles).
    ///
    /// Setup: a Collider2D for blobs/sparks to hit. Put the flame sprite, light, heat Hazard
    /// (Kind = Element, Element = Fire) or blocker on child objects listed in "Lit Objects".
    /// </summary>
    public class Flame : MonoBehaviour, IWaterReactive, IFireReactive, IAirReactive, IPuzzleSignal
    {
        [SerializeField] private bool _startLit = true;
        [SerializeField] private int _waterNeeded = 1;
        [Tooltip("Can Water put this out? (Untick for sacred braziers that must stay lit.)")]
        [SerializeField] private bool _canBeDoused = true;
        [Tooltip("Can a Fire spark light this?")]
        [SerializeField] private bool _canBeLit = true;
        [Tooltip("Can an Air gust blow this out? (\"Fire and Air don't mix!\")")]
        [SerializeField] private bool _canBeBlownOut = true;
        [Tooltip("Seconds a lit flame keeps burning before going out by itself (0 = forever).")]
        [SerializeField] private float _burnDuration;

        [Tooltip("Objects active only while lit (flame sprite, light, Hazard, blocker).")]
        [SerializeField] private GameObject[] _litObjects;
        [Tooltip("Objects active only while out (smoke puff, charred log, cold brazier).")]
        [SerializeField] private GameObject[] _outObjects;

        [SerializeField] private UnityEvent _onDoused;
        [SerializeField] private UnityEvent _onIgnited;

        public bool IsLit { get; private set; }

        // IPuzzleSignal: "on" while lit (used by PuzzleLock).
        public bool IsSignalOn => IsLit;
        public event Action SignalChanged;

        private int _waterReceived;
        private Coroutine _burnRoutine;

        private void Awake() => SetLit(_startLit, false);

        public void OnWatered(WaterHit hit)
        {
            if (!IsLit || !_canBeDoused) return;
            _waterReceived++;
            if (_waterReceived >= _waterNeeded) Douse();
        }

        public void OnIgnited(FireHit hit)
        {
            if (_canBeLit) Ignite();
        }

        public void OnGusted(AirHit hit)
        {
            if (_canBeBlownOut) Douse();
        }

        public void Douse()
        {
            if (!IsLit) return;
            SetLit(false, true);
        }

        public void Ignite()
        {
            if (IsLit)
            {
                RestartBurnTimer(); // re-lighting a timed flame tops it up
                return;
            }
            _waterReceived = 0;
            SetLit(true, true);
        }

        private void SetLit(bool lit, bool fireEvents)
        {
            IsLit = lit;
            ObjectToggle.SetAll(_litObjects, lit);
            ObjectToggle.SetAll(_outObjects, !lit);

            if (lit) RestartBurnTimer();
            else if (_burnRoutine != null) { StopCoroutine(_burnRoutine); _burnRoutine = null; }

            if (!fireEvents) return;
            if (lit) Fx.Embers(transform.position + Vector3.up * 0.6f, 14);
            else Fx.Steam(transform.position + Vector3.up * 0.6f);
            if (lit) _onIgnited?.Invoke();
            else _onDoused?.Invoke();
            SignalChanged?.Invoke();
        }

        private void RestartBurnTimer()
        {
            if (_burnRoutine != null) StopCoroutine(_burnRoutine);
            _burnRoutine = _burnDuration > 0f && isActiveAndEnabled ? StartCoroutine(BurnOut()) : null;
        }

        private IEnumerator BurnOut()
        {
            yield return new WaitForSeconds(_burnDuration);
            _burnRoutine = null;
            Douse();
        }
    }
}

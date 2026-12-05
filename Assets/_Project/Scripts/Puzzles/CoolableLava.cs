using System.Collections;
using Cloudfall.Core;
using Cloudfall.Elements;
using UnityEngine;
using UnityEngine.Events;

namespace Cloudfall.Puzzles
{
    /// <summary>
    /// A piece of lava that Water cools into a solid stone platform (Ember Peak:
    /// "Water + Fire on lava = cooled stone"). It can heat up again after a while.
    ///
    /// Setup (one tile or a strip):
    ///  • Root: a trigger Collider2D for blobs to hit + this script.
    ///  • "Hot Objects": lava sprite + Hazard (Kind = Element, Element = Fire, Harms All Forms).
    ///  • "Cool Objects": stone sprite + solid BoxCollider2D on the Ground layer.
    /// </summary>
    public class CoolableLava : MonoBehaviour, IWaterReactive
    {
        [SerializeField] private int _waterNeeded = 1;
        [Tooltip("Seconds it stays cool (0 = cools forever).")]
        [SerializeField] private float _coolDuration = 6f;
        [Tooltip("The cooled stone blinks for this many seconds before turning back to lava.")]
        [SerializeField] private float _warningTime = 1.2f;

        [SerializeField] private GameObject[] _hotObjects;
        [SerializeField] private GameObject[] _coolObjects;
        [Tooltip("Optional steam puff when cooled.")]
        [SerializeField] private GameObject _steamEffect;

        [SerializeField] private UnityEvent _onCooled;
        [SerializeField] private UnityEvent _onReheated;

        public bool IsCool { get; private set; }

        private int _waterReceived;
        private Coroutine _routine;

        private void Awake() => SetCool(false, false);

        public void OnWatered(WaterHit hit)
        {
            if (IsCool)
            {
                if (_routine != null) { StopCoroutine(_routine); _routine = StartCoroutine(CoolTimer()); } // top up
                return;
            }
            _waterReceived++;
            if (_waterReceived < _waterNeeded) return;

            if (_steamEffect != null) Instantiate(_steamEffect, hit.Point, Quaternion.identity);
            SetCool(true, true);
            if (_coolDuration > 0f) _routine = StartCoroutine(CoolTimer());
        }

        private IEnumerator CoolTimer()
        {
            float calm = Mathf.Max(0f, _coolDuration - _warningTime);
            SetBlink(true);
            yield return new WaitForSeconds(calm);

            // Blink the stone so the player knows it's about to melt.
            float t = 0f;
            while (t < _warningTime)
            {
                SetBlink(Mathf.Repeat(t, 0.2f) < 0.1f);
                t += Time.deltaTime;
                yield return null;
            }
            SetBlink(true);
            _routine = null;
            _waterReceived = 0;
            SetCool(false, true);
        }

        private void SetCool(bool cool, bool fireEvents)
        {
            IsCool = cool;
            ObjectToggle.SetAll(_hotObjects, !cool);
            ObjectToggle.SetAll(_coolObjects, cool);
            if (!fireEvents) return;
            if (cool) Fx.Steam(transform.position, 8);
            else Fx.Embers(transform.position, 6);
            if (cool) _onCooled?.Invoke();
            else _onReheated?.Invoke();
        }

        private void SetBlink(bool visible)
        {
            if (_coolObjects == null) return;
            foreach (GameObject go in _coolObjects)
            {
                if (go == null) continue;
                foreach (SpriteRenderer sr in go.GetComponentsInChildren<SpriteRenderer>())
                    sr.enabled = visible;
            }
        }
    }
}

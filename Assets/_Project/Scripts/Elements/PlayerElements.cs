using System;
using System.Collections.Generic;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// Owns Nim's element powers: which are unlocked, which is equipped,
    /// cycling (Q/E, LB/RB) and using (J, X/Square).
    /// Put on the player next to the power components.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerElements : MonoBehaviour
    {
        [Tooltip("Powers unlocked from the start (for testing a region on its own).")]
        [SerializeField] private List<ElementType> _startUnlocked = new List<ElementType>();

        /// <summary>Raised the moment a power is regained.</summary>
        public event Action<ElementType> PowerUnlocked;
        /// <summary>Raised when the equipped power changes (null = none).</summary>
        public event Action<ElementPower> EquippedChanged;

        public ElementPower Equipped => _equippedIndex >= 0 ? _unlocked[_equippedIndex] : null;
        public IReadOnlyList<ElementPower> Unlocked => _unlocked;

        private PlayerController _controller;
        private readonly Dictionary<ElementType, ElementPower> _powers = new Dictionary<ElementType, ElementPower>();
        private readonly List<ElementPower> _unlocked = new List<ElementPower>();
        private int _equippedIndex = -1;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            foreach (ElementPower power in GetComponents<ElementPower>())
            {
                if (_powers.ContainsKey(power.Element))
                {
                    Debug.LogWarning($"Duplicate {power.Element} power on {name}, ignoring one.", this);
                    continue;
                }
                _powers.Add(power.Element, power);
                power.Initialize(this, _controller);
            }
        }

        private void Start()
        {
            foreach (ElementType e in _startUnlocked) Unlock(e);
        }

        private void Update()
        {
            ElementPower equipped = Equipped;
            if (_controller.InputLocked)
            {
                if (equipped != null) equipped.OnUseHeld(false);
                return;
            }

            PlayerInputReader input = _controller.InputReader;
            if (input.CyclePower != 0) Cycle(input.CyclePower);

            equipped = Equipped;
            if (equipped == null) return;
            if (input.PowerPressed) equipped.TryActivate();
            equipped.OnUseHeld(input.PowerHeld);
        }

        public bool IsUnlocked(ElementType element) =>
            _powers.TryGetValue(element, out ElementPower p) && p.IsUnlocked;

        /// <summary>Regain a power and equip it. Safe to call twice.</summary>
        public void Unlock(ElementType element)
        {
            if (!_powers.TryGetValue(element, out ElementPower power))
            {
                Debug.LogWarning($"No {element} power component on {name}. Add it to the player.", this);
                return;
            }
            if (power.IsUnlocked) return;

            power.IsUnlocked = true;
            _unlocked.Add(power);
            _unlocked.Sort((a, b) => a.Element.CompareTo(b.Element)); // keep story order for cycling
            power.OnUnlocked();
            PowerUnlocked?.Invoke(element);
            Equip(_unlocked.IndexOf(power));
        }

        public void Equip(ElementType element)
        {
            int index = _unlocked.FindIndex(p => p.Element == element);
            if (index >= 0) Equip(index);
        }

        private void Cycle(int direction)
        {
            if (_unlocked.Count < 2) return;
            int next = (_equippedIndex + direction + _unlocked.Count) % _unlocked.Count;
            Equip(next);
        }

        private void Equip(int index)
        {
            if (index == _equippedIndex) return;
            ElementPower old = Equipped;
            if (old != null)
            {
                old.OnUseHeld(false);
                old.IsEquipped = false;
                old.OnUnequipped();
            }
            _equippedIndex = index;
            ElementPower now = Equipped;
            if (now != null)
            {
                now.IsEquipped = true;
                now.OnEquipped();
            }
            EquippedChanged?.Invoke(now);
        }
    }
}

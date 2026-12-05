using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// Base class for every element power. Add the concrete power components
    /// (WaterPower, EarthPower, ...) to the player; they stay dormant until
    /// <see cref="PlayerElements.Unlock"/> is called (usually by an ElementOrb).
    /// </summary>
    public abstract class ElementPower : MonoBehaviour
    {
        [Tooltip("Seconds between uses.")]
        [SerializeField] protected float _cooldown = 0.25f;

        public abstract ElementType Element { get; }
        public bool IsUnlocked { get; internal set; }
        public bool IsEquipped { get; internal set; }

        protected PlayerController Controller { get; private set; }
        protected PlayerElements Owner { get; private set; }

        private float _nextUseTime;

        /// <summary>0 = ready, 1 = just used. Handy for UI.</summary>
        public float Cooldown01 =>
            _cooldown <= 0f ? 0f : Mathf.Clamp01((_nextUseTime - Time.time) / _cooldown);

        internal void Initialize(PlayerElements owner, PlayerController controller)
        {
            Owner = owner;
            Controller = controller;
            OnInitialized();
        }

        /// <summary>Called by PlayerElements when the use button is pressed.</summary>
        public bool TryActivate()
        {
            if (!IsUnlocked || Time.time < _nextUseTime) return false;
            if (!Activate()) return false;
            _nextUseTime = Time.time + _cooldown;
            return true;
        }

        /// <summary>Do the power. Return false if nothing happened (no cooldown is spent).</summary>
        protected abstract bool Activate();

        /// <summary>Called every frame while equipped with the "use" button state (for hold-to-use powers).</summary>
        public virtual void OnUseHeld(bool held) { }

        protected virtual void OnInitialized() { }
        /// <summary>Called once when the power is regained. Passive bonuses go here.</summary>
        public virtual void OnUnlocked() { }
        public virtual void OnEquipped() { }
        public virtual void OnUnequipped() { }
    }
}

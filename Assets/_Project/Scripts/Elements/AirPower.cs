using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// 🌬️ Air: "Gust". While Nim is in Air form:
    ///  • DOUBLE JUMP: press jump again in mid-air.
    ///  • GLIDE: hold jump while falling to drift down slowly.
    ///  • GUST (J): a burst of wind in front of Nim that spins windmills, blows out flames and
    ///    pushes light objects. Used in the air it also gives a short AIR DASH (once per jump).
    /// Remember: Air form is weak to Earth ("Air and Earth don't mix!").
    /// </summary>
    public class AirPower : ElementPower
    {
        [Header("Double jump")]
        [SerializeField] private int _extraAirJumps = 1;

        [Header("Glide (hold jump while falling)")]
        [SerializeField] private bool _canGlide = true;
        [Tooltip("Max fall speed while gliding, tiles/s.")]
        [SerializeField] private float _glideFallSpeed = 2.2f;

        [Header("Gust (J)")]
        [Tooltip("How far the gust reaches in front of Nim, tiles.")]
        [SerializeField] private float _gustRange = 3f;
        [SerializeField] private float _gustHeight = 1.6f;
        [Tooltip("Speed added to light physics objects in the gust.")]
        [SerializeField] private float _pushSpeed = 7f;
        [Tooltip("Heavier objects (like stone blocks) aren't pushed. Air is weak to Earth after all!")]
        [SerializeField] private float _maxPushMass = 2f;
        [SerializeField] private GameObject _gustEffect;

        [Header("Air dash (gust in the air)")]
        [SerializeField] private bool _dashInAir = true;
        [SerializeField] private float _dashSpeed = 13f;
        [SerializeField] private float _dashDuration = 0.14f;

        public override ElementType Element => ElementType.Air;
        public bool IsGliding { get; private set; }
        public bool IsDashing { get; private set; }

        /// <summary>Raised on every gust with its origin and direction (for SFX / VFX).</summary>
        public event Action<Vector2, Vector2> Gusted;

        private readonly HashSet<IAirReactive> _hitThisGust = new HashSet<IAirReactive>();
        private Rigidbody2D _rb;
        private bool _dashUsed;

        protected override void OnInitialized() => _rb = GetComponent<Rigidbody2D>();

        public override void OnEquipped() => Controller.ExtraAirJumps = _extraAirJumps;

        public override void OnUnequipped()
        {
            Controller.ExtraAirJumps = 0;
            SetGliding(false);
        }

        private void Update()
        {
            if (!IsEquipped) return;
            if (Controller.IsGrounded) _dashUsed = false;

            bool glide = _canGlide
                         && !Controller.IsGrounded
                         && !Controller.InputLocked
                         && !Controller.VelocityOverride.HasValue
                         && Controller.InputReader.JumpHeld
                         && Controller.Velocity.y < 0f;
            SetGliding(glide);
        }

        private void SetGliding(bool glide)
        {
            if (glide == IsGliding) return;
            IsGliding = glide;
            Controller.FallSpeedOverride = glide ? _glideFallSpeed : (float?)null;
        }

        protected override bool Activate()
        {
            if (IsDashing) return false;
            Gust();
            if (_dashInAir && !Controller.IsGrounded && !_dashUsed)
            {
                _dashUsed = true;
                StartCoroutine(DashRoutine());
            }
            return true;
        }

        private void Gust()
        {
            int facing = Controller.FacingDirection;
            Vector2 dir = new Vector2(facing, 0f);
            Vector2 origin = (Vector2)transform.position + new Vector2(0f, 0.5f);
            Vector2 center = origin + dir * (_gustRange * 0.5f + 0.2f);
            Vector2 size = new Vector2(_gustRange, _gustHeight);

            _hitThisGust.Clear();
            foreach (Collider2D col in Physics2D.OverlapBoxAll(center, size, 0f))
            {
                Rigidbody2D body = col.attachedRigidbody;
                if (body != null && body == _rb) continue;

                IAirReactive reactive = col.GetComponentInParent<IAirReactive>();
                if (reactive != null)
                {
                    if (_hitThisGust.Add(reactive)) reactive.OnGusted(new AirHit(origin, dir, gameObject));
                    continue;
                }

                if (body != null && body.bodyType == RigidbodyType2D.Dynamic && body.mass <= _maxPushMass)
                    body.linearVelocity += dir * _pushSpeed + Vector2.up * (_pushSpeed * 0.25f);
            }

            if (_gustEffect != null)
                Instantiate(_gustEffect, center, Quaternion.Euler(0f, facing < 0 ? 180f : 0f, 0f));
            Gusted?.Invoke(origin, dir);
        }

        private IEnumerator DashRoutine()
        {
            IsDashing = true;
            SetGliding(false);
            Vector2 dashVelocity = new Vector2(Controller.FacingDirection * _dashSpeed, 0f);
            Controller.VelocityOverride = dashVelocity;
            yield return new WaitForSeconds(_dashDuration);
            // Only release if nothing else (respawn, another power) took over meanwhile.
            if (Controller.VelocityOverride.HasValue && Controller.VelocityOverride.Value == dashVelocity)
                Controller.VelocityOverride = null;
            IsDashing = false;
        }

        private void OnDrawGizmosSelected()
        {
            int facing = Application.isPlaying && Controller != null ? Controller.FacingDirection : 1;
            Vector2 origin = (Vector2)transform.position + new Vector2(0f, 0.5f);
            Vector2 center = origin + new Vector2(facing, 0f) * (_gustRange * 0.5f + 0.2f);
            Gizmos.color = new Color(0.93f, 0.95f, 0.97f);
            Gizmos.DrawWireCube(center, new Vector3(_gustRange, _gustHeight));
        }
    }
}

using System;
using System.Collections.Generic;
using Cloudfall.Core;
using UnityEngine;

namespace Cloudfall.Player
{
    /// <summary>
    /// Side-view platformer movement for Nim, tuned for "fluid" feel:
    /// acceleration curves, variable jump height, coyote time, jump buffering,
    /// apex hang, faster fall and a terminal fall speed.
    ///
    /// Setup: Rigidbody2D (Dynamic) + a Collider2D (Capsule or Box) on the same object,
    /// plus PlayerInputReader. Assign a PlayerMovementSettings asset (optional: defaults are used if empty).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings _settings;
        [Tooltip("Collider used for the ground probe. Auto-found if empty.")]
        [SerializeField] private Collider2D _bodyCollider;

        // ---------- Events (for visuals, audio, VFX) ----------
        /// <summary>Raised when a jump starts. Bool = true if it was an air (extra) jump.</summary>
        public event Action<bool> Jumped;
        /// <summary>Raised on landing with the downward speed at impact.</summary>
        public event Action<float> Landed;

        // ---------- Public state ----------
        public bool IsGrounded { get; private set; }
        public int FacingDirection { get; private set; } = 1;
        public Vector2 Velocity => _rb.linearVelocity;
        public PlayerMovementSettings Settings => _settings;
        public PlayerInputReader InputReader => _input;

        /// <summary>When true, player input is ignored (cutscenes, dialogue, respawn).</summary>
        public bool InputLocked { get; set; }

        /// <summary>Extra jumps allowed in mid-air. The Air power will set this to 1 (double jump).</summary>
        public int ExtraAirJumps { get; set; }

        /// <summary>
        /// Optional cap on fall speed set by powers (e.g. Air glide). Null = use settings.maxFallSpeed.
        /// </summary>
        public float? FallSpeedOverride { get; set; }

        /// <summary>
        /// When set, normal movement is skipped and Nim moves at exactly this velocity with no gravity
        /// (Earth stomp, dashes, cutscene moves). Ground checks and Landed events still run.
        /// Cleared automatically by <see cref="Teleport"/>.
        /// </summary>
        public Vector2? VelocityOverride { get; set; }

        /// <summary>True during a physics step where an updraft is lifting Nim.</summary>
        public bool IsLifted { get; private set; }

        // ---------- Internals ----------
        private float _liftAcceleration;   // requested this step by updrafts (strongest wins)
        private float _liftMaxRiseSpeed;
        private float _windRequestX;       // requested this step by wind zones (strongest wins)
        private float _windX;              // current wind push, eased toward the request
        private const float WindResponse = 30f; // tiles/s² — how fast wind picks up / dies down
        private Rigidbody2D _rb;
        private PlayerInputReader _input;
        private readonly List<Collider2D> _groundHits = new List<Collider2D>(4);
        private ContactFilter2D _groundFilter;
        private IMovingGround _groundMover;   // moving platform we're standing on, if any
        private Vector2 _lastPlatformVelocity;

        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private bool _isJumping;        // in the rising part of a jump we started
        private bool _jumpCutApplied;
        private bool _inJumpArc;        // jumped since last grounded (rising or falling)
        private int _airJumpsLeft;
        private float _lastFallSpeed;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _input = GetComponent<PlayerInputReader>();
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_settings == null) _settings = ScriptableObject.CreateInstance<PlayerMovementSettings>();

            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.freezeRotation = true;
            _rb.sleepMode = RigidbodySleepMode2D.NeverSleep; // keep trigger "stay" events (updrafts, hazards) firing
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            _groundFilter = new ContactFilter2D { useTriggers = false };
            _groundFilter.SetLayerMask(_settings.groundLayers);
        }

        private void Update()
        {
            // Buffer jump presses in Update so a press between physics steps is never lost.
            if (!InputLocked && _input.JumpPressed)
                _jumpBufferTimer = _settings.jumpBufferTime;
            else
                _jumpBufferTimer -= Time.deltaTime;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            PlayerMovementSettings s = _settings;
            Vector2 v = _rb.linearVelocity;

            // ---- Ground ----
            bool wasGrounded = IsGrounded;
            IsGrounded = CheckGround(v.y);
            if (IsGrounded)
            {
                _coyoteTimer = s.coyoteTime;
                _airJumpsLeft = ExtraAirJumps;
                _isJumping = false;
                _inJumpArc = false;
                if (!wasGrounded)
                {
                    Landed?.Invoke(_lastFallSpeed);
                    _lastFallSpeed = 0f;
                }
            }
            else
            {
                _coyoteTimer -= dt;
            }

            // ---- Scripted movement (stomp etc.) replaces everything below ----
            if (VelocityOverride.HasValue)
            {
                Vector2 forced = VelocityOverride.Value;
                _rb.gravityScale = 0f;
                if (forced.y < 0f) _lastFallSpeed = -forced.y;
                _lastPlatformVelocity = Vector2.zero;
                _rb.linearVelocity = forced;
                _windX = 0f;
                ClearLift();
                _windRequestX = 0f;
                return;
            }

            // ---- Horizontal: accelerate toward target speed ----
            // Work in "run velocity" (relative to the platform under us) so moving
            // platforms carry Nim without fighting the acceleration curve.
            Vector2 platformVelocity = IsGrounded && _groundMover != null ? _groundMover.Velocity : Vector2.zero;
            float runX = v.x - _lastPlatformVelocity.x - _windX;

            float moveX = InputLocked ? 0f : _input.MoveX;
            float targetX = moveX * s.maxRunSpeed;
            bool hasInput = Mathf.Abs(targetX) > 0.01f;
            float accel = hasInput
                ? (IsGrounded ? s.groundAcceleration : s.airAcceleration)
                : (IsGrounded ? s.groundDeceleration : s.airDeceleration);
            if (hasInput && Mathf.Abs(runX) > 0.01f && Mathf.Sign(targetX) != Mathf.Sign(runX))
                accel *= s.turnMultiplier;
            runX = Mathf.MoveTowards(runX, targetX, accel * dt);
            if (hasInput) FacingDirection = targetX > 0f ? 1 : -1;

            // Wind (gust zones) is added on top of running, easing in and out.
            _windX = Mathf.MoveTowards(_windX, _windRequestX, WindResponse * dt);
            _windRequestX = 0f;

            v.x = runX + platformVelocity.x + _windX;
            // Stick to platforms moving down instead of bouncing off them.
            if (IsGrounded && platformVelocity.y < 0f) v.y = Mathf.Min(v.y, platformVelocity.y);
            _lastPlatformVelocity = platformVelocity;

            // ---- Jump (buffered + coyote, then air jumps) ----
            if (_jumpBufferTimer > 0f)
            {
                if (_coyoteTimer > 0f)
                {
                    StartJump(ref v, false);
                }
                else if (_airJumpsLeft > 0)
                {
                    _airJumpsLeft--;
                    StartJump(ref v, true);
                }
            }

            // ---- Variable jump height: releasing early cuts upward speed once ----
            bool jumpHeld = !InputLocked && _input.JumpHeld;
            if (_isJumping && !_jumpCutApplied && v.y > 0f && !jumpHeld)
            {
                v.y *= s.jumpCutMultiplier;
                _jumpCutApplied = true;
            }
            if (v.y <= 0f) _isJumping = false;

            // ---- Gravity shaping ----
            float gravityMultiplier = 1f;
            if (!IsGrounded)
            {
                if (_inJumpArc && jumpHeld && Mathf.Abs(v.y) < s.apexThreshold)
                    gravityMultiplier = s.apexGravityMultiplier;   // floaty hang at the peak
                else if (v.y < 0f)
                    gravityMultiplier = s.fallGravityMultiplier;   // weightier fall
            }

            // ---- Updrafts: rise toward the lift's max speed, no gravity while inside ----
            IsLifted = _liftAcceleration > 0f;
            if (IsLifted)
            {
                if (v.y < _liftMaxRiseSpeed)
                    v.y = Mathf.Min(v.y + _liftAcceleration * dt, _liftMaxRiseSpeed);
                gravityMultiplier = 0f;
                _isJumping = false;
                _inJumpArc = false;
            }
            ClearLift();

            float worldGravity = Mathf.Max(0.0001f, Mathf.Abs(Physics2D.gravity.y));
            _rb.gravityScale = s.Gravity / worldGravity * gravityMultiplier;

            // ---- Terminal velocity ----
            float maxFall = FallSpeedOverride ?? s.maxFallSpeed;
            if (v.y < -maxFall) v.y = -maxFall;
            if (v.y < 0f) _lastFallSpeed = -v.y;

            _rb.linearVelocity = v;
        }

        private void StartJump(ref Vector2 v, bool airJump)
        {
            v.y = _settings.JumpVelocity;
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _isJumping = true;
            _inJumpArc = true;
            _jumpCutApplied = false;
            IsGrounded = false;
            Jumped?.Invoke(airJump);
        }

        private bool CheckGround(float verticalVelocity)
        {
            _groundMover = null;
            if (_bodyCollider == null) return false;

            // Moving up faster than the platform under us = not grounded
            // (prevents re-grounding on the frame we jump, but allows rising lifts).
            float riseAllowance = Mathf.Max(0.01f, _lastPlatformVelocity.y + 0.01f);
            if (verticalVelocity > riseAllowance) return false;

            GetGroundProbe(out Vector2 center, out Vector2 size);
            _groundHits.Clear();
            Physics2D.OverlapBox(center, size, 0f, _groundFilter, _groundHits);
            foreach (Collider2D hit in _groundHits)
            {
                if (hit.attachedRigidbody == _rb) continue; // ignore our own colliders
                _groundMover = hit.GetComponentInParent<IMovingGround>();
                return true;
            }
            return false;
        }

        private void GetGroundProbe(out Vector2 center, out Vector2 size)
        {
            Bounds b = _bodyCollider.bounds;
            float depth = _settings != null ? _settings.groundCheckDepth : 0.08f;
            float width = _settings != null ? _settings.groundCheckWidth : 0.9f;
            center = new Vector2(b.center.x, b.min.y - depth * 0.5f);
            size = new Vector2(b.size.x * width, depth);
        }

        /// <summary>Instantly move the player (respawn, doors). Clears velocity and jump state.</summary>
        public void Teleport(Vector2 position)
        {
            _rb.position = position;
            transform.position = position;
            _rb.linearVelocity = Vector2.zero;
            VelocityOverride = null;
            _windX = 0f;
            _windRequestX = 0f;
            _lastPlatformVelocity = Vector2.zero;
            _groundMover = null;
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _isJumping = false;
            _inJumpArc = false;
            _lastFallSpeed = 0f;
        }

        /// <summary>
        /// Lift Nim upward during the next physics step (updrafts). Call it every physics step
        /// while Nim is inside, e.g. from OnTriggerStay2D. The strongest request wins.
        /// </summary>
        public void ApplyLift(float acceleration, float maxRiseSpeed)
        {
            if (acceleration <= _liftAcceleration) return;
            _liftAcceleration = acceleration;
            _liftMaxRiseSpeed = maxRiseSpeed;
        }

        /// <summary>
        /// Push Nim sideways during the next physics step (wind gusts), in tiles/s. Call it every
        /// physics step while Nim is inside, e.g. from OnTriggerStay2D. The strongest request wins.
        /// </summary>
        public void ApplyWind(float velocityX)
        {
            if (Mathf.Abs(velocityX) > Mathf.Abs(_windRequestX)) _windRequestX = velocityX;
        }

        private void ClearLift()
        {
            _liftAcceleration = 0f;
            _liftMaxRiseSpeed = 0f;
        }

        /// <summary>Add an external impulse (bounce pads, gusts).</summary>
        public void AddVelocity(Vector2 delta)
        {
            _rb.linearVelocity += delta;
            if (delta.y > 0f) _isJumping = false; // don't let jump-cut eat external launches
        }

        private void OnDrawGizmosSelected()
        {
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_bodyCollider == null) return;
            GetGroundProbe(out Vector2 c, out Vector2 sz);
            Gizmos.color = IsGrounded ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(c, sz);
        }
    }
}

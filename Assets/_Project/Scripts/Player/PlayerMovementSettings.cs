using UnityEngine;

namespace Cloudfall.Player
{
    /// <summary>
    /// All movement tuning values in one asset so designers can tweak feel in Play Mode
    /// without touching code. Units: 1 unit = 1 tile (16 px).
    /// Create via: Assets > Create > Cloudfall > Player Movement Settings.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "Cloudfall/Player Movement Settings")]
    public class PlayerMovementSettings : ScriptableObject
    {
        [Header("Run (tiles / second)")]
        [Tooltip("Top horizontal speed.")]
        public float maxRunSpeed = 7f;
        [Tooltip("How fast Nim reaches top speed on the ground.")]
        public float groundAcceleration = 70f;
        [Tooltip("How fast Nim stops on the ground when input is released.")]
        public float groundDeceleration = 90f;
        [Tooltip("Acceleration while in the air (lower = floatier control).")]
        public float airAcceleration = 45f;
        [Tooltip("Deceleration while in the air.")]
        public float airDeceleration = 30f;
        [Tooltip("Extra acceleration multiplier when reversing direction (snappier turns).")]
        public float turnMultiplier = 1.6f;

        [Header("Jump")]
        [Tooltip("Peak height of a full (held) jump, in tiles.")]
        public float jumpHeight = 3.2f;
        [Tooltip("Seconds to reach the peak of a full jump.")]
        public float timeToApex = 0.38f;
        [Tooltip("Upward velocity is multiplied by this when jump is released early (short hop).")]
        [Range(0f, 1f)] public float jumpCutMultiplier = 0.45f;
        [Tooltip("Gravity multiplier while falling (faster, weightier fall).")]
        public float fallGravityMultiplier = 1.8f;
        [Tooltip("Below this vertical speed near the peak, apex hang gravity applies.")]
        public float apexThreshold = 1.6f;
        [Tooltip("Gravity multiplier at the jump peak while jump is held (floaty hang).")]
        [Range(0.1f, 1f)] public float apexGravityMultiplier = 0.5f;
        [Tooltip("Terminal fall speed.")]
        public float maxFallSpeed = 18f;

        [Header("Assists")]
        [Tooltip("Seconds after walking off a ledge where a jump still works.")]
        public float coyoteTime = 0.1f;
        [Tooltip("Seconds a jump press is remembered before landing.")]
        public float jumpBufferTime = 0.12f;

        [Header("Ground Check")]
        [Tooltip("Layers that count as ground. Put the Tilemap and platforms on these.")]
        public LayerMask groundLayers = ~0;
        [Tooltip("Height of the ground probe box under the collider.")]
        public float groundCheckDepth = 0.08f;
        [Tooltip("Width of the probe as a fraction of the collider width.")]
        [Range(0.3f, 1f)] public float groundCheckWidth = 0.9f;

        /// <summary>Gravity (positive number) derived from jump height and time to apex.</summary>
        public float Gravity => 2f * jumpHeight / (timeToApex * timeToApex);

        /// <summary>Initial upward velocity needed to reach jumpHeight.</summary>
        public float JumpVelocity => Gravity * timeToApex;
    }
}

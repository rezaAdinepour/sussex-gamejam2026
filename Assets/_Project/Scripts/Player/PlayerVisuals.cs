using UnityEngine;

namespace Cloudfall.Player
{
    /// <summary>
    /// Juice for Nim: sprite flipping, squash and stretch on jump/land, optional dust puffs
    /// and Animator parameters. Put this on the player root and point it at a child
    /// "Visual" transform that holds the SpriteRenderer (sprite pivot = Bottom, so
    /// squash keeps the feet on the ground).
    ///
    /// Animator parameters set (only if an Animator is assigned):
    ///   float "SpeedX" (abs horizontal speed), float "VelocityY", bool "Grounded", trigger "Jump".
    /// </summary>
    public class PlayerVisuals : MonoBehaviour
    {
        [SerializeField] private PlayerController _controller;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Animator _animator;

        [Header("Squash & Stretch")]
        [SerializeField] private Vector2 _jumpStretch = new Vector2(0.75f, 1.3f);
        [SerializeField] private Vector2 _landSquash = new Vector2(1.3f, 0.7f);
        [Tooltip("Landings slower than this don't squash.")]
        [SerializeField] private float _minLandSpeedForSquash = 4f;
        [Tooltip("How quickly the sprite returns to normal scale.")]
        [SerializeField] private float _recoverSpeed = 14f;

        [Header("Dust (optional)")]
        [SerializeField] private ParticleSystem _jumpDust;
        [SerializeField] private ParticleSystem _landDust;

        private static readonly int SpeedXHash = Animator.StringToHash("SpeedX");
        private static readonly int VelocityYHash = Animator.StringToHash("VelocityY");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int JumpHash = Animator.StringToHash("Jump");

        private Vector3 _baseScale = Vector3.one;

        private void Awake()
        {
            if (_controller == null) _controller = GetComponent<PlayerController>();
            if (_spriteRenderer == null) _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (_visualRoot == null && _spriteRenderer != null) _visualRoot = _spriteRenderer.transform;
            if (_visualRoot != null) _baseScale = _visualRoot.localScale;
        }

        private void OnEnable()
        {
            if (_controller == null) return;
            _controller.Jumped += OnJumped;
            _controller.Landed += OnLanded;
        }

        private void OnDisable()
        {
            if (_controller == null) return;
            _controller.Jumped -= OnJumped;
            _controller.Landed -= OnLanded;
        }

        private void Update()
        {
            if (_controller == null) return;

            if (_spriteRenderer != null)
                _spriteRenderer.flipX = _controller.FacingDirection < 0;

            if (_visualRoot != null)
            {
                float t = 1f - Mathf.Exp(-_recoverSpeed * Time.deltaTime);
                _visualRoot.localScale = Vector3.Lerp(_visualRoot.localScale, _baseScale, t);
            }

            if (_animator != null)
            {
                Vector2 v = _controller.Velocity;
                _animator.SetFloat(SpeedXHash, Mathf.Abs(v.x));
                _animator.SetFloat(VelocityYHash, v.y);
                _animator.SetBool(GroundedHash, _controller.IsGrounded);
            }
        }

        private void OnJumped(bool airJump)
        {
            SetScale(_jumpStretch);
            if (_animator != null) _animator.SetTrigger(JumpHash);
            if (_jumpDust != null && !airJump) _jumpDust.Play();
        }

        private void OnLanded(float impactSpeed)
        {
            if (impactSpeed < _minLandSpeedForSquash) return;
            // Bigger falls squash more (up to the full _landSquash amount).
            float k = Mathf.InverseLerp(_minLandSpeedForSquash, _controller.Settings.maxFallSpeed, impactSpeed);
            SetScale(Vector2.Lerp(Vector2.one, _landSquash, 0.4f + 0.6f * k));
            if (_landDust != null) _landDust.Play();
        }

        private void SetScale(Vector2 factor)
        {
            if (_visualRoot == null) return;
            _visualRoot.localScale = new Vector3(_baseScale.x * factor.x, _baseScale.y * factor.y, _baseScale.z);
        }
    }
}

using System;
using System.Collections;
using UnityEngine;

namespace Cloudfall.Player
{
    /// <summary>
    /// Cosy "no game over" respawn: when Nim touches a hazard it poofs, a short message is shown
    /// (Ben's lines, e.g. "Nim has turned to steam. Water and Fire don't mix!"), and Nim reappears
    /// at the last checkpoint. Put this on the player root.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float _poofDuration = 0.35f;
        [Tooltip("Extra wait while a message is on screen, so the player can read it.")]
        [SerializeField] private float _extraTimeWithMessage = 0.9f;
        [SerializeField] private float _reappearDuration = 0.2f;
        [Tooltip("Optional particle effect played when Nim poofs.")]
        [SerializeField] private ParticleSystem _poofEffect;
        [Tooltip("Renderers hidden while poofed. Auto-found in children if empty.")]
        [SerializeField] private SpriteRenderer[] _renderers;

        /// <summary>Raised when Nim poofs. The string is the message to show (may be null).</summary>
        public event Action<string> Defeated;
        /// <summary>Raised when Nim reappears at the checkpoint.</summary>
        public event Action Respawned;

        public Vector2 RespawnPoint { get; private set; }
        public bool IsRespawning { get; private set; }

        private PlayerController _controller;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            if (_renderers == null || _renderers.Length == 0)
                _renderers = GetComponentsInChildren<SpriteRenderer>();
            RespawnPoint = transform.position; // level start is the first checkpoint
        }

        public void SetRespawnPoint(Vector2 point) => RespawnPoint = point;

        /// <summary>Send Nim back to the last checkpoint, optionally showing a message.</summary>
        public void Respawn(string message = null)
        {
            if (!IsRespawning) StartCoroutine(RespawnRoutine(message));
        }

        private IEnumerator RespawnRoutine(string message)
        {
            IsRespawning = true;
            _controller.InputLocked = true;

            if (_poofEffect != null) _poofEffect.Play();
            SetVisible(false);
            Defeated?.Invoke(message);

            float wait = _poofDuration + (string.IsNullOrEmpty(message) ? 0f : _extraTimeWithMessage);
            yield return new WaitForSeconds(wait);

            _controller.Teleport(RespawnPoint);
            yield return new WaitForSeconds(_reappearDuration);

            SetVisible(true);
            _controller.InputLocked = false;
            IsRespawning = false;
            Respawned?.Invoke();
        }

        private void SetVisible(bool visible)
        {
            foreach (SpriteRenderer r in _renderers)
                if (r != null) r.enabled = visible;
        }
    }
}

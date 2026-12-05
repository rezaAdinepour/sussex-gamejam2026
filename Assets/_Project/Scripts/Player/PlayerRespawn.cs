using System.Collections;
using UnityEngine;

namespace Cloudfall.Player
{
    /// <summary>
    /// Cosy "no death" respawn: when Nim touches a hazard it poofs, waits a moment,
    /// and reappears at the last checkpoint. Put this on the player root.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float _poofDuration = 0.35f;
        [SerializeField] private float _reappearDuration = 0.2f;
        [Tooltip("Optional particle effect played when Nim poofs.")]
        [SerializeField] private ParticleSystem _poofEffect;
        [Tooltip("Renderers hidden while poofed. Auto-found in children if empty.")]
        [SerializeField] private SpriteRenderer[] _renderers;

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

        public void Respawn()
        {
            if (!IsRespawning) StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            IsRespawning = true;
            _controller.InputLocked = true;

            if (_poofEffect != null) _poofEffect.Play();
            SetVisible(false);
            yield return new WaitForSeconds(_poofDuration);

            _controller.Teleport(RespawnPoint);
            yield return new WaitForSeconds(_reappearDuration);

            SetVisible(true);
            _controller.InputLocked = false;
            IsRespawning = false;
        }

        private void SetVisible(bool visible)
        {
            foreach (SpriteRenderer r in _renderers)
                if (r != null) r.enabled = visible;
        }
    }
}

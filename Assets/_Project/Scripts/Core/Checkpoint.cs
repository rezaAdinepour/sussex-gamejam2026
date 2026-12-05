using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Trigger area that saves Nim's respawn point. Needs a Collider2D set to "Is Trigger".
    /// Optionally swaps a sprite (e.g. unlit → lit lantern) when activated.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Where Nim reappears. Defaults to this object's position.")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite _activeSprite;

        private bool _activated;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
            if (respawn == null) return;

            Vector2 point = _spawnPoint != null ? (Vector2)_spawnPoint.position : (Vector2)transform.position;
            respawn.SetRespawnPoint(point);

            if (!_activated)
            {
                _activated = true;
                Fx.Sparkle((Vector2)transform.position + Vector2.up, Fx.SandColor, 16);
                if (_renderer != null && _activeSprite != null) _renderer.sprite = _activeSprite;
            }
        }
    }
}

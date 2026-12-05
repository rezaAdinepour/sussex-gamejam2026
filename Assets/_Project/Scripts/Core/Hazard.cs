using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Water, lava, thorns, bottomless pits: touching this sends Nim back to the last checkpoint.
    /// Works with trigger colliders (pits, water volumes) and solid ones (thorns, a lava Tilemap).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other) => TryRespawn(other);
        private void OnCollisionEnter2D(Collision2D collision) => TryRespawn(collision.collider);

        private static void TryRespawn(Collider2D other)
        {
            PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
            if (respawn != null) respawn.Respawn();
        }
    }
}

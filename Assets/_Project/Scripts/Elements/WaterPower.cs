using System;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// 💧 Water — "Splash". Nim shoots a blob of water forward
    /// (hold Up to aim upward, hold Down in the air to aim down).
    /// Water grows seed pods into vines, fills basins and douses flames.
    /// </summary>
    public class WaterPower : ElementPower
    {
        [Header("Projectile")]
        [Tooltip("WaterBlob prefab. Leave empty to use a runtime placeholder.")]
        [SerializeField] private WaterBlob _blobPrefab;
        [SerializeField] private float _speed = 12f;
        [Tooltip("Spawn offset from the player pivot (x is mirrored by facing).")]
        [SerializeField] private Vector2 _spawnOffset = new Vector2(0.5f, 0.5f);
        [Tooltip("Extra upward kick for a nicer arc when shooting forward.")]
        [SerializeField] private float _forwardLift = 1.5f;
        [Tooltip("Max blobs in the air at once.")]
        [SerializeField] private int _maxActive = 3;

        public override ElementType Element => ElementType.Water;

        /// <summary>Raised on every shot with the launch velocity (for SFX / animation).</summary>
        public event Action<Vector2> Fired;

        private WaterBlob _placeholderTemplate;

        protected override void OnInitialized()
        {
            if (_blobPrefab == null)
            {
                _placeholderTemplate = WaterBlob.CreatePlaceholder();
                _placeholderTemplate.gameObject.SetActive(false);
                _placeholderTemplate.transform.SetParent(transform, false);
            }
        }

        protected override bool Activate()
        {
            if (WaterBlob.ActiveCount >= _maxActive) return false;

            int facing = Controller.FacingDirection;
            float aimY = Controller.InputReader.MoveY;
            Vector2 velocity;
            if (aimY > 0.5f)
                velocity = new Vector2(facing * 0.25f, 1f).normalized * _speed;          // up
            else if (aimY < -0.5f && !Controller.IsGrounded)
                velocity = new Vector2(facing * 0.15f, -1f).normalized * _speed;         // down (air only)
            else
                velocity = new Vector2(facing * _speed, _forwardLift);                    // forward arc

            Vector2 spawn = (Vector2)transform.position + new Vector2(_spawnOffset.x * facing, _spawnOffset.y);
            WaterBlob template = _blobPrefab != null ? _blobPrefab : _placeholderTemplate;
            WaterBlob blob = Instantiate(template, spawn, Quaternion.identity);
            blob.transform.SetParent(null);
            blob.gameObject.SetActive(true);
            blob.Launch(velocity, gameObject);

            Fired?.Invoke(velocity);
            return true;
        }
    }
}

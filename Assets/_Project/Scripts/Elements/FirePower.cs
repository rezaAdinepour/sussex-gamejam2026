using System;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// 🔥 Fire: "Ember". Nim flicks a fast spark forward (hold Up to aim up, Down in the air to aim down).
    /// Sparks light braziers and torches, burn thorn vines, and fizzle out in water.
    /// Remember: Fire form is weak to Air ("Fire and Air don't mix!"), but it can walk
    /// through flames that would turn Water-form Nim to steam.
    /// </summary>
    public class FirePower : ElementPower
    {
        [Header("Spark")]
        [Tooltip("FireSpark prefab. Leave empty to use a runtime placeholder.")]
        [SerializeField] private FireSpark _sparkPrefab;
        [SerializeField] private float _speed = 14f;
        [SerializeField] private Vector2 _spawnOffset = new Vector2(0.5f, 0.55f);
        [SerializeField] private int _maxActive = 2;

        public override ElementType Element => ElementType.Fire;

        /// <summary>Raised on every throw with the launch velocity (for SFX / animation).</summary>
        public event Action<Vector2> Fired;

        private FireSpark _placeholderTemplate;

        protected override void OnInitialized()
        {
            if (_sparkPrefab != null) return;
            _placeholderTemplate = FireSpark.CreatePlaceholder();
            _placeholderTemplate.gameObject.SetActive(false);
            _placeholderTemplate.transform.SetParent(transform, false);
        }

        protected override bool Activate()
        {
            if (FireSpark.ActiveCount >= _maxActive) return false;

            int facing = Controller.FacingDirection;
            float aimY = Controller.InputReader.MoveY;
            Vector2 dir;
            if (aimY > 0.5f) dir = new Vector2(facing * 0.3f, 1f);
            else if (aimY < -0.5f && !Controller.IsGrounded) dir = new Vector2(facing * 0.3f, -1f);
            else dir = new Vector2(facing, 0.05f);
            Vector2 velocity = dir.normalized * _speed;

            Vector2 spawn = (Vector2)transform.position + new Vector2(_spawnOffset.x * facing, _spawnOffset.y);
            FireSpark template = _sparkPrefab != null ? _sparkPrefab : _placeholderTemplate;
            FireSpark spark = Instantiate(template, spawn, Quaternion.identity);
            spark.gameObject.SetActive(true);
            spark.Launch(velocity, gameObject);

            Fired?.Invoke(velocity);
            return true;
        }
    }
}

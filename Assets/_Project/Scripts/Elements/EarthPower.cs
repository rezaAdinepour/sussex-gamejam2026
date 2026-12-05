using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// 🪨 Earth: "Stone". One button, two uses:
    ///  • In the air → STOMP: a short hang, then slam straight down. The shockwave breaks
    ///    cracked blocks under and beside Nim (anything implementing IEarthReactive).
    ///  • On the ground → SUMMON a 1×1 stone block in front of Nim (only one at a time; the old one crumbles).
    /// Remember: Earth form is weak to Water ("Earth and Water don't mix!").
    /// </summary>
    public class EarthPower : ElementPower
    {
        [Header("Stomp (use in the air)")]
        [SerializeField] private float _stompHangTime = 0.08f;
        [SerializeField] private float _stompSpeed = 24f;
        [SerializeField] private float _maxStompTime = 2f;
        [Tooltip("Shockwave box width in tiles, centred on Nim.")]
        [SerializeField] private float _shockwaveWidth = 2.6f;
        [Tooltip("How far above the feet the shockwave reaches (hits walls beside Nim).")]
        [SerializeField] private float _shockwaveHeight = 1.2f;
        [Tooltip("How far below the feet the shockwave reaches (hits the floor Nim lands on).")]
        [SerializeField] private float _shockwaveDepth = 0.4f;
        [Tooltip("Small hop after landing a stomp.")]
        [SerializeField] private float _bounceAfterStomp = 3f;
        [SerializeField] private GameObject _stompEffect;

        [Header("Stone block (use on the ground)")]
        [Tooltip("StoneBlock prefab. Leave empty to use a runtime placeholder.")]
        [SerializeField] private StoneBlock _blockPrefab;
        [SerializeField] private int _maxBlocks = 1;
        [Tooltip("Layer for summoned blocks (must be one of the player's Ground Layers to stand on it).")]
        [SerializeField] private string _blockLayerName = "Ground";
        [Tooltip("What prevents placing a block (solid ground, walls, other blocks, the player).")]
        [SerializeField] private LayerMask _placementBlockers = ~0;

        public override ElementType Element => ElementType.Earth;
        public bool IsStomping { get; private set; }

        /// <summary>Raised when a stomp hits the ground (for camera shake, SFX).</summary>
        public event Action<Vector2> Stomped;
        public event Action<StoneBlock> BlockSummoned;

        private readonly Queue<StoneBlock> _blocks = new Queue<StoneBlock>();
        private readonly HashSet<IEarthReactive> _hitThisStomp = new HashSet<IEarthReactive>();
        private Collider2D _body;
        private Rigidbody2D _rb;

        protected override void OnInitialized()
        {
            _body = GetComponent<Collider2D>();
            _rb = GetComponent<Rigidbody2D>();
        }

        protected override bool Activate()
        {
            if (IsStomping) return false;
            if (!Controller.IsGrounded)
            {
                StartCoroutine(StompRoutine());
                return true;
            }
            return SummonBlock();
        }

        public override void OnUnequipped()
        {
            // Switching form mid-stomp still finishes the stomp; nothing else to clean up.
        }

        // ------------------------------------------------------------------ Stomp

        private IEnumerator StompRoutine()
        {
            IsStomping = true;

            Controller.VelocityOverride = Vector2.zero;          // tiny hang in the air
            yield return new WaitForSeconds(_stompHangTime);
            if (!Controller.VelocityOverride.HasValue) { IsStomping = false; yield break; } // respawned

            Controller.VelocityOverride = new Vector2(0f, -_stompSpeed);
            float t = 0f;
            while (!Controller.IsGrounded && t < _maxStompTime && Controller.VelocityOverride.HasValue)
            {
                t += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            bool landed = Controller.IsGrounded && Controller.VelocityOverride.HasValue;
            Controller.VelocityOverride = null;
            if (landed)
            {
                Impact();
                Controller.AddVelocity(Vector2.up * _bounceAfterStomp);
            }
            IsStomping = false;
        }

        private void Impact()
        {
            Bounds b = _body != null ? _body.bounds : new Bounds(transform.position, Vector3.one);
            Vector2 feet = new Vector2(b.center.x, b.min.y);

            float bottom = feet.y - _shockwaveDepth;
            float top = feet.y + _shockwaveHeight;
            Vector2 center = new Vector2(feet.x, (bottom + top) * 0.5f);
            Vector2 size = new Vector2(_shockwaveWidth, top - bottom);

            _hitThisStomp.Clear();
            foreach (Collider2D col in Physics2D.OverlapBoxAll(center, size, 0f))
            {
                if (col.attachedRigidbody != null && col.attachedRigidbody == _rb) continue;
                IEarthReactive reactive = col.GetComponentInParent<IEarthReactive>();
                if (reactive != null && _hitThisStomp.Add(reactive))
                    reactive.OnStomped(new EarthHit(feet, gameObject));
            }

            if (_stompEffect != null) Instantiate(_stompEffect, feet, Quaternion.identity);
            Stomped?.Invoke(feet);
        }

        // ------------------------------------------------------------------ Stone block

        private bool SummonBlock()
        {
            Bounds b = _body != null ? _body.bounds : new Bounds(transform.position, Vector3.one);
            int facing = Controller.FacingDirection;
            float row = Mathf.Floor(b.min.y + 0.05f) + 0.5f;   // tile row Nim's feet are in

            // Try the nearest free tile in front: same row first, then one row up (onto a step).
            for (int dx = 1; dx <= 2; dx++)
            {
                float col = Mathf.Floor(b.center.x + facing * dx * 0.75f) + 0.5f;
                for (int dy = 0; dy <= 1; dy++)
                {
                    Vector2 pos = new Vector2(col, row + dy);
                    if (IsFree(pos))
                    {
                        PlaceBlock(pos);
                        return true;
                    }
                }
            }
            return false; // nowhere to put it: no cooldown spent
        }

        private bool IsFree(Vector2 pos)
        {
            foreach (Collider2D col in Physics2D.OverlapBoxAll(pos, new Vector2(0.9f, 0.9f), 0f, _placementBlockers))
                if (!col.isTrigger) return false; // includes Nim's own collider: never spawn inside Nim
            return true;
        }

        private void PlaceBlock(Vector2 pos)
        {
            while (_blocks.Count >= Mathf.Max(1, _maxBlocks))
            {
                StoneBlock old = _blocks.Dequeue();
                if (old != null) old.Crumble();
            }

            int layer = LayerMask.NameToLayer(_blockLayerName);
            if (layer < 0) layer = 0;

            StoneBlock block = _blockPrefab != null
                ? Instantiate(_blockPrefab, pos, Quaternion.identity)
                : StoneBlock.CreatePlaceholder(layer);
            block.transform.position = pos;
            block.gameObject.layer = layer;

            _blocks.Enqueue(block);
            BlockSummoned?.Invoke(block);
        }

        private void OnDrawGizmosSelected()
        {
            Collider2D body = GetComponent<Collider2D>();
            if (body == null) return;
            Bounds b = body.bounds;
            float bottom = b.min.y - _shockwaveDepth;
            float top = b.min.y + _shockwaveHeight;
            Gizmos.color = new Color(0.64f, 0.69f, 0.54f);
            Gizmos.DrawWireCube(new Vector3(b.center.x, (bottom + top) * 0.5f), new Vector3(_shockwaveWidth, top - bottom));
        }
    }
}

using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Cloudfall.Visuals
{
    /// <summary>
    /// All of Nim's game-feel effects in one place, driven by events the player scripts already
    /// raise: dust on jump/land/run, wisps while gliding, streaks while dashing, rubble + shake on
    /// stomp, a coloured poof on form change and defeat, and a glow light tinted to the current form.
    /// Add to the Player object; everything is optional and found automatically.
    /// </summary>
    public class PlayerFx : MonoBehaviour
    {
        [Tooltip("Optional soft light around Nim, tinted to the current form.")]
        [SerializeField] private Light2D _glow;
        [SerializeField] private float _hardLandingSpeed = 14f;
        [SerializeField] private float _runDustInterval = 0.22f;
        [SerializeField] private float _trailInterval = 0.06f;

        private PlayerController _controller;
        private PlayerRespawn _respawn;
        private PlayerElements _elements;
        private EarthPower _earth;
        private AirPower _air;
        private WaterPower _water;
        private FirePower _fire;
        private Collider2D _body;

        private float _runTimer, _trailTimer;
        private Color _glowTarget = Color.white;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _respawn = GetComponent<PlayerRespawn>();
            _elements = GetComponent<PlayerElements>();
            _earth = GetComponent<EarthPower>();
            _air = GetComponent<AirPower>();
            _water = GetComponent<WaterPower>();
            _fire = GetComponent<FirePower>();
            _body = GetComponent<Collider2D>();
            if (_glow != null) _glowTarget = _glow.color;
        }

        private void OnEnable()
        {
            if (_controller != null) { _controller.Jumped += OnJumped; _controller.Landed += OnLanded; }
            if (_respawn != null) { _respawn.Defeated += OnDefeated; _respawn.Respawned += OnRespawned; }
            if (_elements != null) _elements.EquippedChanged += OnEquippedChanged;
            if (_earth != null) { _earth.Stomped += OnStomped; _earth.BlockSummoned += OnBlockSummoned; }
            if (_air != null) _air.Gusted += OnGusted;
            if (_water != null) _water.Fired += OnWaterFired;
            if (_fire != null) _fire.Fired += OnFireFired;
        }

        private void OnDisable()
        {
            if (_controller != null) { _controller.Jumped -= OnJumped; _controller.Landed -= OnLanded; }
            if (_respawn != null) { _respawn.Defeated -= OnDefeated; _respawn.Respawned -= OnRespawned; }
            if (_elements != null) _elements.EquippedChanged -= OnEquippedChanged;
            if (_earth != null) { _earth.Stomped -= OnStomped; _earth.BlockSummoned -= OnBlockSummoned; }
            if (_air != null) _air.Gusted -= OnGusted;
            if (_water != null) _water.Fired -= OnWaterFired;
            if (_fire != null) _fire.Fired -= OnFireFired;
        }

        private Vector2 Feet => _body != null
            ? new Vector2(_body.bounds.center.x, _body.bounds.min.y)
            : (Vector2)transform.position;

        private Vector2 Center => _body != null ? (Vector2)_body.bounds.center : (Vector2)transform.position;

        private Vector2 Front => Center + new Vector2(_controller != null ? _controller.FacingDirection * 0.45f : 0.45f, 0f);

        private void Update()
        {
            if (_controller == null) return;

            // Little dust kicks while running on the ground.
            Vector2 v = _controller.Velocity;
            if (_controller.IsGrounded && Mathf.Abs(v.x) > 4f)
            {
                _runTimer -= Time.deltaTime;
                if (_runTimer <= 0f)
                {
                    _runTimer = _runDustInterval;
                    Fx.Dust(Feet, 2, 0.8f);
                }
            }
            else _runTimer = 0f;

            // Trails: wisps while gliding, streaks while dashing.
            bool gliding = _air != null && _air.IsGliding;
            bool dashing = _air != null && _air.IsDashing;
            if (gliding || dashing)
            {
                _trailTimer -= Time.deltaTime;
                if (_trailTimer <= 0f)
                {
                    _trailTimer = dashing ? _trailInterval * 0.5f : _trailInterval * 2f;
                    if (dashing) Fx.Wind(Center, -v.normalized, 2);
                    else Fx.Poof(Center + Vector2.down * 0.2f, Fx.CloudColor, 1);
                }
            }

            if (_glow != null) _glow.color = Color.Lerp(_glow.color, _glowTarget, 8f * Time.deltaTime);
        }

        // ------------------------------------------------------------------ Event handlers

        private void OnJumped(bool airJump)
        {
            if (airJump) Fx.Poof(Feet, Fx.CloudColor, 8);
            else Fx.Dust(Feet, 5);
        }

        private void OnLanded(float fallSpeed)
        {
            float speed = Mathf.Abs(fallSpeed);
            if (speed < 3f) return;
            Fx.Dust(Feet, Mathf.RoundToInt(Mathf.Lerp(4f, 12f, Mathf.InverseLerp(3f, 20f, speed))), 2.2f);
            if (speed >= _hardLandingSpeed) Fx.Shake(0.08f, 0.12f);
        }

        private void OnDefeated(string message)
        {
            Color c = _elements != null && _elements.Equipped != null
                ? Fx.ElementColor(_elements.Equipped.Element)
                : Fx.CloudColor;
            Fx.Poof(Center, c, 18);
            Fx.Shake(0.15f, 0.2f);
        }

        private void OnRespawned() => Fx.Sparkle(Center, Fx.CloudColor, 12, 2f);

        private void OnEquippedChanged(ElementPower power)
        {
            Color c = power != null ? Fx.ElementColor(power.Element) : Fx.CloudColor;
            _glowTarget = c;
            if (Time.timeSinceLevelLoad > 0.2f) Fx.Poof(Center, c, 10); // not on the start-up equip
        }

        private void OnStomped(Vector2 feet)
        {
            Fx.Rubble(feet, Fx.EarthColor, 14);
            Fx.Dust(feet, 10, 3.5f);
            Fx.Shake(0.25f, 0.22f);
        }

        private void OnBlockSummoned(StoneBlock block)
        {
            if (block != null) Fx.Dust(block.transform.position, 10, 2.5f);
        }

        private void OnGusted(Vector2 origin, Vector2 dir) => Fx.Wind(origin, dir, 12);

        private void OnWaterFired(Vector2 velocity) => Fx.Splash(Front, 3);

        private void OnFireFired(Vector2 velocity) => Fx.Embers(Front, 4);
    }
}

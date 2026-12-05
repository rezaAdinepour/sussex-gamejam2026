using Cloudfall.Elements;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// One-line game-feel effects: <c>Fx.Dust(pos)</c>, <c>Fx.Splash(pos)</c>, <c>Fx.Shake(0.2f)</c>...
    ///
    /// Particles are built in code (tiny square "pixels", no art needed) and destroy themselves.
    /// They use the unlit material at Resources/FxUnlit (made by Cloudfall → Build Test Level)
    /// so they stay bright and get picked up by bloom. Swap any call for a hand-made prefab later.
    /// </summary>
    public static class Fx
    {
        // Team palette + element colours.
        public static readonly Color WaterColor = new Color32(0x73, 0xb4, 0xca, 0xff);
        public static readonly Color NatureColor = new Color32(0xa2, 0xb1, 0x8a, 0xff);
        public static readonly Color SandColor = new Color32(0xf1, 0xd4, 0x92, 0xff);
        public static readonly Color FireColor = new Color32(0xf0, 0x8a, 0x3c, 0xff);
        public static readonly Color EmberColor = new Color32(0xff, 0xd2, 0x6a, 0xff);
        public static readonly Color EarthColor = new Color32(0x8a, 0x6f, 0x5a, 0xff);
        public static readonly Color CloudColor = new Color32(0xee, 0xf3, 0xf8, 0xff);
        public static readonly Color SteamColor = new Color32(0xdd, 0xe6, 0xee, 0xff);

        public static Color ElementColor(ElementType element)
        {
            switch (element)
            {
                case ElementType.Water: return WaterColor;
                case ElementType.Earth: return NatureColor;
                case ElementType.Fire:  return FireColor;
                case ElementType.Air:   return CloudColor;
                default:                return Color.white;
            }
        }

        private static Material _material;
        private static Material ParticleMaterial
        {
            get
            {
                if (_material != null) return _material;
                _material = Resources.Load<Material>("FxUnlit");
                if (_material == null)
                {
                    Shader s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                    if (s == null) s = Shader.Find("Sprites/Default");
                    _material = new Material(s);
                }
                return _material;
            }
        }

        // ================================================================== Presets

        /// <summary>Little puff of dust at Nim's feet (jump, land, run).</summary>
        public static void Dust(Vector2 pos, int count = 6, float speed = 1.6f) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = speed, Size = 0.18f, Lifetime = 0.45f, Gravity = -0.05f,
            ColorA = SandColor, ColorB = Color.Lerp(SandColor, Color.white, 0.5f), Angle = 90f, Spread = 160f, Radius = 0.2f
        });

        public static void Splash(Vector2 pos, int count = 10) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 4f, Size = 0.14f, Lifetime = 0.5f, Gravity = 1.2f,
            ColorA = WaterColor, ColorB = Color.Lerp(WaterColor, Color.white, 0.6f), Angle = 90f, Spread = 140f
        });

        public static void Steam(Vector2 pos, int count = 14) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 1.8f, Size = 0.35f, Lifetime = 1.1f, Gravity = -0.25f,
            ColorA = SteamColor, ColorB = Color.white, Angle = 90f, Spread = 70f, Radius = 0.35f, Grow = true
        });

        public static void Embers(Vector2 pos, int count = 10) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 2.6f, Size = 0.12f, Lifetime = 0.8f, Gravity = -0.35f,
            ColorA = FireColor, ColorB = EmberColor, Angle = 90f, Spread = 100f, Radius = 0.2f
        });

        public static void Rubble(Vector2 pos, Color? color = null, int count = 12) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 5f, Size = 0.2f, Lifetime = 0.7f, Gravity = 2.5f,
            ColorA = color ?? EarthColor, ColorB = Color.Lerp(color ?? EarthColor, Color.black, 0.3f),
            Angle = 90f, Spread = 150f, Radius = 0.3f
        });

        public static void Leaves(Vector2 pos, int count = 5) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 1.5f, Size = 0.16f, Lifetime = 0.9f, Gravity = 0.3f,
            ColorA = NatureColor, ColorB = Color.Lerp(NatureColor, SandColor, 0.4f), Angle = 90f, Spread = 180f, Radius = 0.3f
        });

        /// <summary>Twinkly ring, for "something good happened" (runes, checkpoints, pickups).</summary>
        public static void Sparkle(Vector2 pos, Color color, int count = 14, float speed = 3f) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = speed, Size = 0.14f, Lifetime = 0.7f, Gravity = 0f,
            ColorA = color, ColorB = Color.white, Angle = 90f, Spread = 360f, Damping = 0.12f
        });

        /// <summary>Soft round cloud of colour (form change, respawn poof, ash).</summary>
        public static void Poof(Vector2 pos, Color color, int count = 12) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 2.2f, Size = 0.32f, Lifetime = 0.55f, Gravity = 0f,
            ColorA = color, ColorB = Color.Lerp(color, Color.white, 0.5f), Angle = 90f, Spread = 360f,
            Radius = 0.25f, Damping = 0.15f, Grow = true
        });

        /// <summary>Streaks blown in <paramref name="dir"/> (gusts, dash).</summary>
        public static void Wind(Vector2 pos, Vector2 dir, int count = 8) => Burst(new BurstSpec
        {
            Position = pos, Count = count, Speed = 7f, Size = 0.1f, Lifetime = 0.35f, Gravity = 0f,
            ColorA = CloudColor, ColorB = Color.white, Angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg,
            Spread = 35f, Radius = 0.3f, Stretch = true
        });

        // ================================================================== Camera

        /// <summary>Screen shake (units). 0.1 = bump, 0.25 = stomp, 0.4 = big event.</summary>
        public static void Shake(float amount, float duration = 0.2f)
        {
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(amount, duration);
        }

        // ================================================================== Core

        public struct BurstSpec
        {
            public Vector2 Position;
            public int Count;
            public float Speed, Size, Lifetime, Gravity, Radius;
            public Color ColorA, ColorB;
            /// <summary>Centre direction in degrees (90 = up) and total spread (360 = all around).</summary>
            public float Angle, Spread;
            /// <summary>0..1 speed lost over life (makes rings "pop" then hang).</summary>
            public float Damping;
            /// <summary>Particles grow instead of shrink (smoke, steam).</summary>
            public bool Grow;
            /// <summary>Stretch along velocity (wind streaks).</summary>
            public bool Stretch;
            public int SortingOrder;
        }

        public static ParticleSystem Burst(BurstSpec s)
        {
            if (s.Count <= 0) return null;
            var go = new GameObject("Fx");
            go.transform.position = s.Position;
            ParticleSystem ps = NewSystem(go, s.SortingOrder != 0 ? s.SortingOrder : 30, s.Stretch);

            var main = ps.main;
            main.duration = 0.1f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(s.Lifetime * 0.6f, s.Lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(s.Speed * 0.35f, s.Speed);
            main.startSize = new ParticleSystem.MinMaxCurve(s.Size * 0.6f, s.Size);
            main.startColor = new ParticleSystem.MinMaxGradient(s.ColorA, s.ColorB);
            main.gravityModifier = s.Gravity;
            main.maxParticles = s.Count;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)s.Count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = Mathf.Max(0.01f, s.Radius);
            shape.radiusThickness = 1f;
            float spread = Mathf.Clamp(s.Spread <= 0f ? 360f : s.Spread, 1f, 360f);
            shape.arc = spread;
            shape.rotation = new Vector3(0f, 0f, s.Angle - spread * 0.5f);

            if (s.Damping > 0f)
            {
                var limit = ps.limitVelocityOverLifetime;
                limit.enabled = true;
                limit.limit = 0f;
                limit.dampen = s.Damping;
            }

            FadeAndScale(ps, s.Grow);
            ps.Play();
            return ps;
        }

        public enum AmbientKind { Fireflies, Leaves, Embers, Wisps, Motes }

        /// <summary>
        /// A looping particle field covering a box (fireflies over the meadow, embers over lava...).
        /// Works in edit mode too, so the level builder can place them.
        /// </summary>
        public static ParticleSystem CreateAmbient(Transform parent, Vector2 center, Vector2 size, AmbientKind kind)
        {
            var go = new GameObject($"Ambient_{kind}");
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            ParticleSystem ps = NewSystem(go, kind == AmbientKind.Wisps ? -5 : 15, false);

            Color a, b;
            float rate, life, size0, speed, gravity, noise;
            switch (kind)
            {
                case AmbientKind.Fireflies: a = SandColor; b = new Color(1f, 1f, 0.7f); rate = 0.08f; life = 5f; size0 = 0.12f; speed = 0.2f; gravity = 0f; noise = 0.5f; break;
                case AmbientKind.Leaves:    a = NatureColor; b = SandColor; rate = 0.05f; life = 7f; size0 = 0.14f; speed = 0.3f; gravity = 0.03f; noise = 0.6f; break;
                case AmbientKind.Embers:    a = FireColor; b = EmberColor; rate = 0.12f; life = 3.5f; size0 = 0.1f; speed = 0.8f; gravity = -0.08f; noise = 0.4f; break;
                case AmbientKind.Wisps:     a = new Color(1f, 1f, 1f, 0.6f); b = CloudColor; rate = 0.06f; life = 6f; size0 = 0.16f; speed = 1.6f; gravity = 0f; noise = 0.3f; break;
                default:                    a = CloudColor; b = Crystalish; rate = 0.06f; life = 6f; size0 = 0.1f; speed = 0.15f; gravity = -0.02f; noise = 0.3f; break;
            }

            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.7f, life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size0 * 0.6f, size0);
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.gravityModifier = gravity;
            main.maxParticles = 200;

            var emission = ps.emission;
            emission.rateOverTime = Mathf.Max(1f, rate * size.x * size.y);

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            // Box emits along its local +Z; turn it so particles drift sideways (wisps) or up (everything else).
            // The scale is in the box's local axes, so it's swizzled to stay flat in world XY after the turn.
            if (kind == AmbientKind.Wisps)
            {
                shape.rotation = new Vector3(0f, 90f, 0f);   // local Z → world X
                shape.scale = new Vector3(0f, size.y, size.x);
            }
            else
            {
                shape.rotation = new Vector3(-90f, 0f, 0f);  // local Z → world Y
                shape.scale = new Vector3(size.x, 0f, size.y);
            }

            var n = ps.noise;
            n.enabled = true;
            n.strength = noise;
            n.frequency = 0.4f;
            n.scrollSpeed = 0.2f;

            FadeAndScale(ps, false, twinkle: kind == AmbientKind.Fireflies || kind == AmbientKind.Motes);
            return ps;
        }

        private static readonly Color Crystalish = new Color32(0xc9, 0xb3, 0xee, 0xff);

        private static ParticleSystem NewSystem(GameObject go, int sortingOrder, bool stretch)
        {
            var ps = go.AddComponent<ParticleSystem>();
            // A new system starts playing at once; it must be stopped before changing duration.
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ParticleMaterial;
            r.sortingOrder = sortingOrder;
            if (stretch)
            {
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = 0.06f;
                r.lengthScale = 1f;
            }
            return ps;
        }

        private static void FadeAndScale(ParticleSystem ps, bool grow, bool twinkle = false)
        {
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                twinkle
                    ? new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.2f, 0.45f),
                              new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) }
                    : new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, grow
                ? AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f)
                : AnimationCurve.Linear(0f, 1f, 1f, 0.3f));
        }
    }
}

using System.IO;
using Cloudfall.Core;
using Cloudfall.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Cloudfall.EditorTools
{
    /// <summary>
    /// The "make it pretty" half of the test level builder: generated pixel art (dirt, grass,
    /// hills, clouds, flowers), 2D lights, parallax backgrounds, post-processing (bloom, vignette,
    /// colour), ambient particles and per-region atmosphere. All placeholders until Ben's art lands.
    /// </summary>
    public static partial class TestLevelBuilder
    {
        private static Sprite _dirt, _grass, _hillFar, _hillMid, _hillNear, _clouds, _horizon, _tuft, _bush;
        private static Sprite[] _flowers;
        private static Sprite _orb;
        private static bool _dryDecor;
        private static Material _unlit;
        private static SpriteRenderer _horizonGlow;

        // ================================================================== Lights

        private static Light2D BuildGlobalLight()
        {
            var go = new GameObject("Global Light 2D");
            var light = go.AddComponent<Light2D>();
            SetLightType(light, 4); // Light2D.LightType.Global
            light.intensity = 1f;
            return light;
        }

        /// <summary>A soft point light. <paramref name="localPos"/> is relative to <paramref name="parent"/>.</summary>
        private static Light2D PointLight(Transform parent, Vector2 localPos, Color color, float intensity, float radius, bool flicker)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light2D>();
            SetLightType(light, 3, falloff: 0.6f); // Light2D.LightType.Point
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = radius * 0.1f;
            if (flicker) go.AddComponent<LightFlicker>();
            return light;
        }

        private static void SetLightType(Light2D light, int type, float falloff = -1f)
        {
            var so = new SerializedObject(light);
            SerializedProperty t = so.FindProperty("m_LightType");
            if (t != null) t.intValue = type;
            SerializedProperty f = so.FindProperty("m_FalloffIntensity");
            if (f != null && falloff >= 0f) f.floatValue = falloff;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ================================================================== Post-processing

        private static void BuildPostProcessing(Camera cam)
        {
            string dir = Root + "/Rendering";
            string path = dir + "/TestLevelVolume.asset";
            Directory.CreateDirectory(dir);
            AssetDatabase.DeleteAsset(path);

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.6f);
            bloom.scatter.Override(0.65f);

            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.24f);
            vignette.smoothness.Override(0.45f);

            var color = profile.Add<ColorAdjustments>();
            color.saturation.Override(8f);
            color.contrast.Override(6f);

            foreach (VolumeComponent c in profile.components)
            {
                c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(c, profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var volume = new GameObject("Global Volume").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;

            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        }

        // ================================================================== Background

        private static void BuildBackground(Transform cam, bool tower = false)
        {
            var root = new GameObject("Background").transform;
            Vector3 c = cam.position;

            // Warm glow along the bottom of the sky (unlit, stays on screen, recoloured per region).
            var glowGo = new GameObject("HorizonGlow");
            glowGo.transform.SetParent(root, false);
            glowGo.transform.position = new Vector3(c.x, c.y - 7f, 0f);
            glowGo.transform.localScale = new Vector3(40f, 3f, 1f);
            _horizonGlow = glowGo.AddComponent<SpriteRenderer>();
            _horizonGlow.sprite = _horizon;
            _horizonGlow.sharedMaterial = _unlit;
            _horizonGlow.color = Sand;
            _horizonGlow.sortingOrder = -100;
            AddParallax(glowGo, cam, Vector2.one, 0f);

            ParallaxStrip(root, cam, "Clouds", _clouds, c.y + 2.2f, new Vector2(0.95f, 0.97f), new Color(1f, 1f, 1f, 0.9f), -95, false, 0.15f);
            ParallaxStrip(root, cam, "Mountains", _hillFar, c.y - 4f, new Vector2(0.92f, 0.92f), Hex("b4d0da"), -90, true, 0f);
            ParallaxStrip(root, cam, "Hills", _hillMid, c.y - 5.5f, new Vector2(0.8f, 0.85f), Hex("9db99a"), -80, true, 0f);
            ParallaxStrip(root, cam, "Forest", _hillNear, c.y - 7f, new Vector2(0.6f, 0.75f), Hex("7f9b72"), -70, true, 0f);

            if (!tower) return;
            // Climbing: the hills sink away below and cloud banks drift past at different heights.
            // A layer with factor f placed at c.y + D·(1−f) crosses the middle of the screen when the camera has risen D.
            ParallaxStrip(root, cam, "CloudBankLow", _clouds, c.y + 12f * 0.4f, new Vector2(1f, 0.6f), new Color(1f, 1f, 1f, 0.85f), -85, false, 0.25f);
            ParallaxStrip(root, cam, "CloudBankMid", _clouds, c.y + 24f * 0.4f + 1f, new Vector2(1f, 0.6f), new Color(1f, 0.97f, 0.95f, 0.85f), -85, false, -0.2f);
            ParallaxStrip(root, cam, "CloudBankHigh", _clouds, c.y + 32f * 0.55f, new Vector2(1f, 0.45f), new Color(1f, 0.95f, 0.98f, 0.9f), -75, false, 0.35f);
        }

        private static void ParallaxStrip(Transform root, Transform cam, string name, Sprite sprite, float y,
            Vector2 factor, Color color, int order, bool fillBelow, float drift)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(cam.position.x, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(800f, sprite.bounds.size.y);
            sr.color = color;
            sr.sortingOrder = order;

            if (fillBelow)
            {
                // Solid colour under the strip so the camera never sees past the bottom of it.
                var fill = new GameObject("Fill").AddComponent<SpriteRenderer>();
                fill.transform.SetParent(go.transform, false);
                fill.transform.localPosition = new Vector3(0f, -20f, 0f);
                fill.transform.localScale = new Vector3(800f, 40f, 1f);
                fill.sprite = _square;
                fill.color = new Color(color.r * HillFill, color.g * HillFill, color.b * HillFill, color.a);
                fill.sortingOrder = order;
            }
            AddParallax(go, cam, factor, drift);
        }

        private static void AddParallax(GameObject go, Transform cam, Vector2 factor, float drift)
        {
            var p = go.AddComponent<ParallaxLayer>();
            Set(p, "_factor", s => s.vector2Value = factor);
            Set(p, "_drift", s => s.floatValue = drift);
            Set(p, "_wrapWidth", s => s.floatValue = 16f);
            SetRef(p, "_camera", cam);
        }

        // ================================================================== Ambience + atmosphere

        private static void BuildAmbience()
        {
            var root = new GameObject("Ambience").transform;
            Ambient(root, new Vector2(23f, 3f), new Vector2(46f, 6f), Fx.AmbientKind.Fireflies);
            Ambient(root, new Vector2(23f, 6f), new Vector2(46f, 6f), Fx.AmbientKind.Leaves);
            Ambient(root, new Vector2(58f, 1f), new Vector2(24f, 9f), Fx.AmbientKind.Motes);
            Ambient(root, new Vector2(85f, 2f), new Vector2(30f, 6f), Fx.AmbientKind.Embers);
            Ambient(root, new Vector2(130f, 15f), new Vector2(60f, 10f), Fx.AmbientKind.Wisps);
            Ambient(root, new Vector2(150f, 14f), new Vector2(22f, 8f), Fx.AmbientKind.Motes);
        }

        private static void Ambient(Transform root, Vector2 center, Vector2 size, Fx.AmbientKind kind)
        {
            ParticleSystem ps = Fx.CreateAmbient(root, center, size, kind);
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = _unlit; // keep the asset reference in the scene
        }

        private static void BuildAtmosphere(Camera cam, Light2D globalLight,
            (string, float, string, string, string, float)[] zones = null, bool useY = false, float blend = 6f)
        {
            var go = new GameObject("Atmosphere");
            var director = go.AddComponent<AtmosphereDirector>();
            SetRef(director, "_camera", cam);
            SetRef(director, "_globalLight", globalLight);
            SetRef(director, "_horizonGlow", _horizonGlow);
            Set(director, "_useY", p => p.boolValue = useY);
            Set(director, "_blend", p => p.floatValue = blend);

            //                  name       startX  sky       horizon   light     intensity
            zones ??= new (string, float, string, string, string, float)[]
            {
                ("Meadow",   0f,   "9fcfdf", "f1d492", "fff6e8", 1.00f),
                ("Water",    15f,  "8cc6d9", "cdeaf0", "e8f6ff", 0.95f),
                ("Earth",    47f,  "a7b9a0", "e6d7a8", "f3ead8", 0.82f),
                ("Fire",     71f,  "e0a27a", "ffcf8a", "ffd9b0", 0.70f),
                ("Air",      101f, "bfe3f2", "ffffff", "f4fbff", 1.05f),
                ("Storm",    141f, "6f6aa6", "f2a6c0", "c9c3ff", 0.60f),
            };
            Set(director, "_zones", p =>
            {
                p.arraySize = zones.Length;
                for (int i = 0; i < zones.Length; i++)
                {
                    SerializedProperty z = p.GetArrayElementAtIndex(i);
                    z.FindPropertyRelative("name").stringValue = zones[i].Item1;
                    z.FindPropertyRelative("startX").floatValue = zones[i].Item2;
                    z.FindPropertyRelative("sky").colorValue = Hex(zones[i].Item3);
                    z.FindPropertyRelative("horizon").colorValue = Hex(zones[i].Item4);
                    z.FindPropertyRelative("light").colorValue = Hex(zones[i].Item5);
                    z.FindPropertyRelative("lightIntensity").floatValue = zones[i].Item6;
                }
            });
        }

        /// <summary>Scatter grass tufts, flowers and bushes along a stretch of ground.</summary>
        private static void Decorate(float x0, float x1, float top)
        {
            if (x1 - x0 < 2f) return;
            var rng = new System.Random(Mathf.RoundToInt(x0 * 73f + top * 31f));
            bool fire = _dryDecor || (x0 >= 70f && x0 < 100f);
            Color dry = Hex("c9b078");

            for (float x = x0 + 0.5f; x < x1 - 0.5f; x += 1f)
            {
                double roll = rng.NextDouble();
                Sprite s = null;
                Color tint = Color.white;
                if (roll < 0.35) { s = _tuft; if (fire) tint = dry; }
                else if (roll < 0.47 && !fire) s = _flowers[rng.Next(_flowers.Length)];
                else if (roll < 0.53) { s = _bush; if (fire) tint = dry; }
                if (s == null) continue;

                var sr = new GameObject("Decor").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(_level, false);
                sr.transform.position = new Vector3(x + (float)(rng.NextDouble() - 0.5) * 0.6f, top, 0f);
                if (rng.NextDouble() < 0.5) sr.flipX = true;
                sr.sprite = s;
                sr.color = tint;
                sr.sortingOrder = 2;
            }
        }

        // ================================================================== Assets

        private static void MakeUnlitMaterial()
        {
            string dir = Root + "/Resources";
            string path = dir + "/FxUnlit.mat";
            _unlit = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (_unlit != null) return;
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            Directory.CreateDirectory(dir);
            _unlit = new Material(shader) { name = "FxUnlit" };
            AssetDatabase.CreateAsset(_unlit, path);
        }

        private const float HillFill = 0.88f;

        private static void MakeArtSprites()
        {
            _dirt = MakeTexSprite("dirt", 16, 16, DirtPixels(), new Vector2(0.5f, 0.5f), true);
            _grass = MakeTexSprite("grass_top", 16, 8, GrassPixels(), new Vector2(0.5f, 0.5f), true);
            _hillFar = MakeTexSprite("bg_mountains", 256, 96, HillPixels(256, 96, 0.45f, 0.4f, 11, false, true), new Vector2(0.5f, 0f), true);
            _hillMid = MakeTexSprite("bg_hills", 256, 96, HillPixels(256, 96, 0.4f, 0.22f, 23, false, false), new Vector2(0.5f, 0f), true);
            _hillNear = MakeTexSprite("bg_forest", 256, 96, HillPixels(256, 96, 0.3f, 0.15f, 37, true, false), new Vector2(0.5f, 0f), true);
            _clouds = MakeTexSprite("bg_clouds", 256, 64, CloudPixels(256, 64, 5), new Vector2(0.5f, 0.5f), true);
            _horizon = MakeTexSprite("bg_horizon", 16, 64, HorizonPixels(16, 64), new Vector2(0.5f, 0f), false, smooth: true);
            _tuft = MakeTexSprite("decor_tuft", 16, 16, TuftPixels(), new Vector2(0.5f, 0f), false);
            _bush = MakeTexSprite("decor_bush", 16, 16, BushPixels(), new Vector2(0.5f, 0f), false);
            _orb = MakeTexSprite("orb", 16, 16, OrbPixels(), new Vector2(0.5f, 0.5f), false);
            _flowers = new[]
            {
                MakeTexSprite("decor_flower_pink", 16, 16, FlowerPixels(Hex("f4a6b8")), new Vector2(0.5f, 0f), false),
                MakeTexSprite("decor_flower_white", 16, 16, FlowerPixels(Color.white), new Vector2(0.5f, 0f), false),
                MakeTexSprite("decor_flower_blue", 16, 16, FlowerPixels(Water), new Vector2(0.5f, 0f), false),
            };
            MakePeopleSprites();
        }

        private static Sprite MakeTexSprite(string name, int w, int h, Color32[] pixels, Vector2 pivot, bool repeat, bool smooth = false,
            Vector4 border = default)
        {
            Directory.CreateDirectory(GeneratedDir);
            string path = $"{GeneratedDir}/{name}.png";
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point;
            importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = border; // L, B, R, T in pixels (for 9-sliced sprites)
            var s = new TextureImporterSettings();
            importer.ReadTextureSettings(s);
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = pivot;
            s.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(s);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ------------------------------------------------------------------ Pixel generators
        // Arrays are bottom row first (Unity texture order).

        private static int Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        private static Color32[] DirtPixels()
        {
            var px = new Color32[16 * 16];
            Color32 a = EarthCol, dark = Hex("7a604d"), light = Hex("9c826c"), pebble = Hex("b39a82");
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int r = Hash(x, y, 7) % 100;
                px[y * 16 + x] = r < 12 ? dark : r < 20 ? light : r < 22 ? pebble : a;
            }
            return px;
        }

        private static Color32[] GrassPixels()
        {
            int[] blade = { 1, 3, 2, 0, 2, 3, 1, 2, 0, 3, 2, 1, 3, 0, 2, 1 };
            Color32 green = Nature, dark = Hex("8a9a72"), tip = Hex("b9c79c"), clear = new Color32(0, 0, 0, 0);
            var px = new Color32[16 * 8];
            for (int row = 0; row < 8; row++) // row 0 = top
            for (int x = 0; x < 16; x++)
            {
                Color32 c;
                if (row < 3) c = row >= 3 - blade[x] ? (row == 3 - blade[x] ? tip : green) : clear;
                else if (row < 6) c = green;
                else c = Hash(x, row, 3) % 3 == 0 ? (Color32)EarthCol : dark;
                px[(7 - row) * 16 + x] = c;
            }
            return px;
        }

        private static Color32[] HillPixels(int w, int h, float baseFrac, float amp, int seed, bool trees, bool peaks)
        {
            var px = new Color32[w * h];
            var heights = new float[w];
            float p1 = seed * 0.37f, p2 = seed * 1.13f, p3 = seed * 2.71f;
            for (int x = 0; x < w; x++)
            {
                float t = x / (float)w * Mathf.PI * 2f;
                float n = 0.6f * Mathf.Sin(t * 1 + p1) + 0.3f * Mathf.Sin(t * 3 + p2) + 0.15f * Mathf.Sin(t * 7 + p3);
                if (peaks) n = 0.5f * Mathf.Sin(t * 2 + p1) + 0.5f * (1f - Mathf.Abs(Mathf.Sin(t * 5 + p2))) - 0.2f;
                heights[x] = h * (baseFrac + amp * n * 0.5f);
            }

            Color32 fill = new Color(HillFill, HillFill, HillFill, 1f), rim = Color.white, clear = new Color32(0, 0, 0, 0);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float top = heights[x];
                px[y * w + x] = y > top ? clear : (y > top - 1.5f ? rim : fill);
                if (peaks && y <= top && y > top - 6f && top > h * 0.55f) px[y * w + x] = rim; // snowy caps
            }

            if (trees)
            {
                var rng = new System.Random(seed);
                for (int tx = 4; tx < w; tx += 9 + rng.Next(14))
                {
                    int r = 4 + rng.Next(4);
                    int cy = Mathf.RoundToInt(heights[tx]) + r + 1;
                    for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (dx * dx + dy * dy > r * r) continue;
                        int x = ((tx + dx) % w + w) % w, y = cy + dy;
                        if (y < 0 || y >= h) continue;
                        px[y * w + x] = dy > r - 2 || (dx < 0 && dy > 0) ? rim : fill;
                    }
                }
            }
            return px;
        }

        private static Color32[] CloudPixels(int w, int h, int seed)
        {
            var px = new Color32[w * h];
            var rng = new System.Random(seed);
            Color32 white = Color.white, shade = Hex("dfe7ef"), clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < px.Length; i++) px[i] = clear;

            int floor = 14;
            for (int cx = 20; cx < w; cx += 45 + rng.Next(30))
            {
                int puffs = 3 + rng.Next(3);
                for (int p = 0; p < puffs; p++)
                {
                    int r = 6 + rng.Next(9);
                    int px0 = cx + (p - puffs / 2) * 9 + rng.Next(5);
                    int py0 = floor + r / 2 + rng.Next(6);
                    for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (dx * dx + dy * dy > r * r) continue;
                        int x = ((px0 + dx) % w + w) % w, y = py0 + dy;
                        if (y < floor || y >= h) continue;
                        px[y * w + x] = y < floor + 3 ? shade : white;
                    }
                }
            }
            return px;
        }

        private static Color32[] HorizonPixels(int w, int h)
        {
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float a = Mathf.Pow(1f - y / (float)(h - 1), 1.6f);
                for (int x = 0; x < w; x++) px[y * w + x] = new Color(1f, 1f, 1f, a);
            }
            return px;
        }

        private static Color32[] FromArt(string[] art, params (char, Color)[] palette)
        {
            var px = new Color32[16 * 16];
            for (int row = 0; row < 16; row++)
            for (int x = 0; x < 16; x++)
            {
                Color32 c = new Color32(0, 0, 0, 0);
                foreach ((char key, Color col) in palette) if (art[row][x] == key) c = col;
                px[(15 - row) * 16 + x] = c;
            }
            return px;
        }

        private static Color32[] OrbPixels() => FromArt(new[]
        {
            "................", "......####......", "....########....", "...##hh######...",
            "..##hhh#######..", "..##hh########..", ".##############.", ".##############.",
            ".##############.", ".#############s.", "..###########s..", "..##########ss..",
            "...#######sss...", "....#ssssss.....", "......####......", "................",
        }, ('#', Color.white), ('h', Color.white), ('s', new Color(0.8f, 0.82f, 0.88f)));

        private static Color32[] TuftPixels() => FromArt(new[]
        {
            "................", "................", "................", "................",
            "................", "................", "................", "................",
            "................", "................", "......l...l.....", "...l..g..lg.....",
            "...g.lg..g.g.l..", "....ggg.gg.g.g..", "....gggggggggg..", "...dgggggggggd..",
        }, ('g', Nature), ('l', Hex("c3d0a8")), ('d', Hex("8a9a72")));

        private static Color32[] BushPixels() => FromArt(new[]
        {
            "................", "................", "................", "................",
            "................", "................", "................", "......llll......",
            "....llgggggl....", "...lgggggggggl..", "..lgggggggggggg.", "..ggggggggggggd.",
            "..ggggggggggggdd", "..dggggggggggddd", "...ddgggggggddd.", "....dddddddddd..",
        }, ('g', Hex("8fa376")), ('l', Hex("b3c497")), ('d', Hex("6f8259")));

        private static Color32[] FlowerPixels(Color petal) => FromArt(new[]
        {
            "................", "................", "................", "................",
            "................", "................", "................", "................",
            "......p.........", ".....pcp........", "......p.........", "......s..p......",
            "......s.pcp.....", ".....ls..s......", "......s.ls......", "......s..s......",
        }, ('p', petal), ('c', Sand), ('s', Hex("7f9b62")), ('l', Nature));
    }
}

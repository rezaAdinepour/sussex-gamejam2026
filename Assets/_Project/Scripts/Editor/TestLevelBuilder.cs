using System;
using System.IO;
using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using Cloudfall.Puzzles;
using Cloudfall.UI;
using Cloudfall.Visuals;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Cloudfall.EditorTools
{
    /// <summary>
    /// Menu: Cloudfall → Build Test Level.
    /// Builds a greybox scene (Assets/_Project/Scenes/TestLevel.unity) with Nim, a follow camera,
    /// the respawn message UI and one example of every power and puzzle piece, left to right:
    ///   Start → Water → Earth → Fire → Air → Finale (four element runes).
    /// All four powers are unlocked from the start for testing (Q/E switches form).
    /// Safe to run again: it rebuilds the scene from scratch.
    /// </summary>
    public static partial class TestLevelBuilder
    {
        private const string Root = "Assets/_Project";
        private const string GeneratedDir = Root + "/Art/Sprites/Generated";
        private const string ScenePath = Root + "/Scenes/TestLevel.unity";

        // Team palette.
        private static readonly Color Water = Hex("73b4ca");
        private static readonly Color Nature = Hex("a2b18a");
        private static readonly Color Sand = Hex("f1d492");
        private static readonly Color FireCol = Hex("f08a3c");
        private static readonly Color EarthCol = Hex("8a6f5a");
        private static readonly Color Cloud = Hex("eef3f8");
        private static readonly Color Crystal = Hex("a77fd6");
        private static readonly Color Rock = Hex("6f5848");
        private static readonly Color Dark = Hex("3a2e2e");
        private static readonly Color Ink = Hex("2b2f45");

        // Enum indices used through SerializedObject.
        private const int KindFall = 0, KindElement = 1;
        private const int ElWater = 1, ElEarth = 2, ElFire = 3, ElAir = 4;
        private const int PlateStoneOnly = 2;

        private static Sprite _square, _squareBottom, _nim;
        private static int _groundLayer;
        private static Transform _level;

        [MenuItem("Cloudfall/Build Test Level")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            _bubbleClampX = new Vector2(-10000f, 10000f);

            _groundLayer = EnsureLayer("Ground");
            int playerLayer = EnsureLayer("Player");
            MakeSprites();
            MakeArtSprites();
            MakeUnlitMaterial();
            PlayerMovementSettings settings = MakeMovementSettings();
            PhysicsMaterial2D noFriction = MakeNoFrictionMaterial();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _level = new GameObject("Level").transform;

            GameObject player = BuildPlayer(settings, noFriction, playerLayer, new Vector2(2f, 0.05f));
            Camera cam = BuildCamera(player.transform);
            var globalLight = BuildGlobalLight();
            BuildPostProcessing(cam);
            BuildBackground(cam.transform);
            BuildUI();

            BuildStart();
            BuildWater();
            BuildEarth();
            BuildFire();
            BuildAir();
            BuildFinale();
            BuildFallZone();

            BuildAmbience();
            BuildAtmosphere(cam, globalLight);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = player;
            Debug.Log($"Cloudfall test level built: {ScenePath}. Press Play! (A/D move, Space jump, J power, Q/E switch form)");
        }

        // ================================================================== Player, camera, UI

        private static GameObject BuildPlayer(PlayerMovementSettings settings, PhysicsMaterial2D noFriction, int layer, Vector2 pos,
            bool allPowers = true)
        {
            var go = new GameObject("Player") { layer = layer };
            go.transform.position = pos;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.sharedMaterial = noFriction;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.75f, 0.95f);
            col.offset = new Vector2(0f, 0.475f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            var sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = _nimBody;
            sr.sortingOrder = 10;
            AddFace(visual.transform);

            go.AddComponent<PlayerInputReader>();
            var controller = go.AddComponent<PlayerController>();
            SetRef(controller, "_settings", settings);
            go.AddComponent<PlayerVisuals>();
            go.AddComponent<PlayerRespawn>();
            var elements = go.AddComponent<PlayerElements>();
            go.AddComponent<PlayerFormVisuals>();
            go.AddComponent<WaterPower>();
            go.AddComponent<EarthPower>();
            go.AddComponent<FirePower>();
            go.AddComponent<AirPower>();

            var fx = go.AddComponent<PlayerFx>();
            SetRef(fx, "_glow", PointLight(go.transform, new Vector2(0f, 0.5f), Color.white, 0.45f, 3.5f, false));
            var voice = go.AddComponent<NimVoice>();
            SetRef(voice, "_bubble", CreateBubble(go.transform, new Vector2(0f, 1.35f)));

            Set(elements, "_startUnlocked", p =>
            {
                p.arraySize = allPowers ? 4 : 0;
                for (int i = 0; i < p.arraySize; i++) p.GetArrayElementAtIndex(i).enumValueIndex = i + 1; // Water..Air
            });
            return go;
        }

        private static Camera BuildCamera(Transform target)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(target.position.x, target.position.y + 1.5f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("9fcfdf");
            go.AddComponent<AudioListener>();
            var follow = go.AddComponent<CameraFollow>();
            SetRef(follow, "_target", target);
            return cam;
        }

        private static void BuildUI()
        {
            var canvasGo = new GameObject("UI");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            UIText(canvasGo.transform, "Controls",
                "A/D move   Space jump (hold to glide as Air)   J use power   Q/E switch form",
                24f, TextAlignmentOptions.BottomLeft, Ink);

            var panel = new GameObject("DefeatMessage", typeof(RectTransform));
            panel.transform.SetParent(canvasGo.transform, false);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = new Vector2(0.2f, 0.74f);
            rt.anchorMax = new Vector2(0.8f, 0.86f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            panel.AddComponent<Image>().color = new Color(0.17f, 0.18f, 0.27f, 0.85f);
            panel.AddComponent<CanvasGroup>();
            var ui = panel.AddComponent<DefeatMessageUI>();
            TextMeshProUGUI text = UIText(panel.transform, "Text", "", 36f, TextAlignmentOptions.Center, Sand);
            SetRef(ui, "_text", text);

            // Collectible counter (top right; hides itself when the level has no wisps).
            var counter = canvasGo.AddComponent<WispCounterUI>();
            SetRef(counter, "_text", UIText(canvasGo.transform, "WispCounter", "", 30f, TextAlignmentOptions.TopRight, Ink));

            // Area title card ("Power 1 · Water").
            GameObject title = Panel(canvasGo.transform, "AreaTitle", new Vector2(0.25f, 0.56f), new Vector2(0.75f, 0.74f),
                new Color(0.17f, 0.18f, 0.27f, 0.55f));
            title.AddComponent<CanvasGroup>();
            var titleUi = title.AddComponent<AreaTitleUI>();
            SetRef(titleUi, "_title", UIText(title.transform, "Title", "", 64f, TextAlignmentOptions.Top, Sand));
            SetRef(titleUi, "_subtitle", UIText(title.transform, "Subtitle", "", 34f, TextAlignmentOptions.Bottom, Color.white));

            // Ending card.
            GameObject ending = Panel(canvasGo.transform, "Ending", Vector2.zero, Vector2.one, new Color(0.1f, 0.1f, 0.2f, 0.7f));
            ending.AddComponent<CanvasGroup>();
            var endingUi = ending.AddComponent<EndingUI>();
            SetRef(endingUi, "_body", UIText(ending.transform, "Body", "", 80f, TextAlignmentOptions.Center, Sand));

            BuildRunHud(canvasGo.transform);
        }

        private static GameObject Panel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var image = panel.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return panel;
        }

        // ================================================================== Level sections

        private static void BuildStart()
        {
            Ground(-6f, 14f, 0f);
            Box("LeftWall", new Vector2(-5.5f, 6f), new Vector2(1f, 12f), Rock);
            Checkpoint(1f, 0f);
            Sign(6f, 4.5f, "CLOUDFALL TEST LEVEL\nAll 4 powers unlocked. Q/E switches form.\nWalk right →");
        }

        private static void BuildWater()
        {
            Checkpoint(15f, 0f);
            Ground(14f, 26f, 0f);
            Ground(26f, 32f, 4f);
            Ground(32f, 40f, 0f);
            Ground(40f, 46f, 4f);

            // Vine seed → leaf ladder up to the ledge.
            Sign(20f, 5f, "WATER form: shoot the seed (J)\nto grow a vine ladder");
            var seed = new GameObject("VineSeed");
            seed.transform.SetParent(_level, false);
            seed.transform.position = new Vector2(24.5f, 0f);
            Trigger(seed, new Vector2(0.8f, 0.8f), new Vector2(0f, 0.4f));
            GameObject seedSprite = Visual(seed.transform, "Seed", new Vector2(0f, 0.3f), new Vector2(0.6f, 0.6f), EarthCol);
            GameObject leaf1 = Leaf(seed.transform, new Vector2(24.5f, 1.5f));
            GameObject leaf2 = Leaf(seed.transform, new Vector2(25.3f, 2.9f));
            var vine = seed.AddComponent<VineSeed>();
            SetRefs(vine, "_vineParts", leaf1, leaf2);
            SetRef(vine, "_seedRenderer", seedSprite.GetComponent<SpriteRenderer>());

            // Basin → lift.
            Sign(35f, 6f, "Fill the basin with water (4 splashes)\nto raise the lift");
            GameObject lift = Platform("Lift", new Vector2(38.5f, 0.25f), new Vector2(2f, 0.5f), Sand, new Vector2(0f, 3.5f), 2f);
            var basin = new GameObject("WaterBasin") { layer = _groundLayer };
            basin.transform.SetParent(_level, false);
            basin.transform.position = new Vector2(34.5f, 0f);
            var basinCol = basin.AddComponent<BoxCollider2D>();
            basinCol.size = new Vector2(1.6f, 1f);
            basinCol.offset = new Vector2(0f, 0.5f);
            Visual(basin.transform, "Bowl", new Vector2(0f, 0.5f), new Vector2(1.6f, 1f), Rock);
            GameObject level = Visual(basin.transform, "WaterLevel", new Vector2(0f, 0.15f), new Vector2(1.3f, 0.75f), Water, _squareBottom, 1);
            var basinComp = basin.AddComponent<WaterBasin>();
            SetRef(basinComp, "_waterLevelVisual", level.transform);
            SetRefs(basinComp, "_linkedPlatforms", lift.GetComponent<MovingPlatform>());

            // Fire blocking the ledge: douse it.
            Sign(43f, 8.5f, "Douse the fire with water.\n(Water form touching fire = steam!)");
            BuildFlame("BlockingFire", new Vector2(44f, 4f), startLit: true, blocker: true, burnDuration: 0f);
        }

        private static void BuildEarth()
        {
            Checkpoint(47f, 0f);
            Ground(46f, 52f, 0f);
            Sign(49f, 4.5f, "EARTH form: jump, then J in the air\n= STOMP the cracked floor");
            for (int i = 0; i < 4; i++)
            {
                GameObject cracked = Box("CrackedBlock", new Vector2(52.5f + i, -0.5f), Vector2.one, Hex("9c826c"));
                cracked.AddComponent<CrackedBlock>();
            }
            Box("TallWall", new Vector2(57f, 3.25f), new Vector2(2f, 9.5f), Rock); // corridor runs underneath
            Ground(52f, 62f, -4f);
            Ground(62f, 70f, 0f);
            Sign(60f, 2.2f, "On the ground, J = summon a stone block.\nStand on it to climb out");

            // Plate (stone only) → door.
            GameObject door = Platform("Door", new Vector2(67.5f, 4f), new Vector2(1f, 8f), Rock, new Vector2(0f, 5f), 4f);
            var plate = new GameObject("PressurePlate");
            plate.transform.SetParent(_level, false);
            plate.transform.position = new Vector2(64.5f, 0f);
            Trigger(plate, new Vector2(1.2f, 0.4f), new Vector2(0f, 0.2f));
            GameObject plateVisual = Visual(plate.transform, "PlateVisual", new Vector2(0f, 0.1f), new Vector2(1.2f, 0.2f), Sand);
            var plateComp = plate.AddComponent<PressurePlate>();
            Set(plateComp, "_activatedBy", p => p.enumValueIndex = PlateStoneOnly);
            SetRef(plateComp, "_plateVisual", plateVisual.transform);
            SetRefs(plateComp, "_linkedPlatforms", door.GetComponent<MovingPlatform>());
            Sign(65f, 9f, "Summon a stone block ONTO the plate\nto hold the door open");
        }

        private static void BuildFire()
        {
            Checkpoint(71f, 0f);
            Ground(70f, 76f, 0f);
            Sign(72f, 8f, "FIRE form: throw a spark (J)\nto burn the thorns");
            for (int x = 0; x < 2; x++)
            for (int y = 0; y < 7; y++)
            {
                GameObject thorns = Box("Thorns", new Vector2(74.5f + x, 0.5f + y), Vector2.one, Hex("6b7d4f"));
                thorns.AddComponent<BurnableThorns>();
            }

            // Lava you cool with water.
            Ground(76f, 82f, -1f, decorate: false);
            Sign(79f, 4f, "WATER form: cool the lava\ninto stone to cross");
            for (int i = 0; i < 6; i++) BuildLavaTile(new Vector2(76.5f + i, -0.5f));

            // Two timed braziers → updraft up the cliff.
            Ground(82f, 100f, 0f);
            Flame b1 = BuildFlame("Brazier", new Vector2(86f, 0f), startLit: false, blocker: false, burnDuration: 10f);
            Flame b2 = BuildFlame("Brazier", new Vector2(94f, 0f), startLit: false, blocker: false, burnDuration: 10f);
            Updraft updraft = BuildUpdraft(new Vector2(98f, 7f), new Vector2(2f, 14f));
            var lockGo = new GameObject("BrazierLock");
            lockGo.transform.SetParent(_level, false);
            var puzzleLock = lockGo.AddComponent<PuzzleLock>();
            SetRefs(puzzleLock, "_inputs", b1, b2);
            SetRefs(puzzleLock, "_linkedUpdrafts", updraft);
            Sign(90f, 5f, "Light BOTH braziers with sparks (they burn out!)\nto start the updraft. Don't ride it as FIRE form!");
        }

        private static void BuildAir()
        {
            Ground(100f, 112f, 10f);
            Checkpoint(101f, 10f);
            Sign(106f, 14.5f, "AIR form: double jump, hold Space to glide,\nJ in the air = dash. Cross the gap!");

            Ground(120f, 162f, 10f);
            Checkpoint(121f, 10f);

            // Windmill → door.
            GameObject door = Platform("WindDoor", new Vector2(128.5f, 14f), new Vector2(1f, 8f), Rock, new Vector2(0f, 5f), 4f);
            var mill = new GameObject("Windmill");
            mill.transform.SetParent(_level, false);
            mill.transform.position = new Vector2(124f, 10f);
            Trigger(mill, new Vector2(1.6f, 1.6f), new Vector2(0f, 2f));
            Visual(mill.transform, "Pole", new Vector2(0f, 1f), new Vector2(0.2f, 2f), EarthCol);
            var blades = new GameObject("Blades").transform;
            blades.SetParent(mill.transform, false);
            blades.localPosition = new Vector3(0f, 2f, 0f);
            Visual(blades, "BladeA", Vector2.zero, new Vector2(2f, 0.3f), Cloud, null, 2);
            Visual(blades, "BladeB", Vector2.zero, new Vector2(0.3f, 2f), Cloud, null, 2);
            var windmill = mill.AddComponent<Windmill>();
            SetRef(windmill, "_blades", blades);
            Set(windmill, "_thresholdOnly", p => p.boolValue = true);
            SetRefs(windmill, "_linkedPlatforms", door.GetComponent<MovingPlatform>());
            Sign(124f, 15.5f, "AIR form: gust (J) the windmill\nto open the door");

            // Rhythmic wind (Air) and crystal spikes (Earth).
            BuildWindGust(new Vector2(133f, 12f), new Vector2(6f, 4f));
            for (int i = 0; i < 2; i++)
            {
                var spikes = new GameObject("CrystalSpikes");
                spikes.transform.SetParent(_level, false);
                spikes.transform.position = new Vector2(137.5f + i, 10f);
                Visual(spikes.transform, "Sprite", new Vector2(0f, 0.3f), new Vector2(0.8f, 0.6f), Crystal);
                Trigger(spikes, new Vector2(0.9f, 0.6f), new Vector2(0f, 0.3f));
                AddHazard(spikes, KindElement, ElEarth, false);
                PointLight(spikes.transform, new Vector2(0f, 0.4f), Crystal, 0.9f, 1.8f, true);
            }
            Sign(135f, 16f, "Wind gusts are AIR (bad for Fire form).\nCrystal spikes are EARTH (bad for Air form).");
        }

        private static void BuildFinale()
        {
            Checkpoint(141f, 10f);
            Sign(146.5f, 15.5f, "FINALE: wake each rune with its element\nWater, Earth (stomp next to it), Fire, Air");
            var runes = new ElementSwitch[4];
            int[] elements = { ElWater, ElEarth, ElFire, ElAir };
            Color[] colors = { Water, Nature, FireCol, Cloud };
            for (int i = 0; i < 4; i++)
            {
                var rune = new GameObject($"Rune_{(ElementType)elements[i]}");
                rune.transform.SetParent(_level, false);
                rune.transform.position = new Vector2(143f + i * 2f, 10f);
                var col = rune.AddComponent<BoxCollider2D>();
                col.size = new Vector2(0.8f, 1.6f);
                col.offset = new Vector2(0f, 0.8f);
                GameObject off = Visual(rune.transform, "Inactive", new Vector2(0f, 0.8f), new Vector2(0.8f, 1.6f), colors[i] * 0.45f + Color.black * 0.55f);
                GameObject on = Visual(rune.transform, "Active", new Vector2(0f, 0.8f), new Vector2(0.8f, 1.6f), colors[i], null, 1);
                var sw = rune.AddComponent<ElementSwitch>();
                Set(sw, "_element", p => p.enumValueIndex = elements[i]);
                GameObject glow = PointLight(rune.transform, new Vector2(0f, 0.9f), colors[i], 1.2f, 3f, true).gameObject;
                SetRefs(sw, "_activeObjects", on, glow);
                SetRefs(sw, "_inactiveObjects", off);
                runes[i] = sw;
            }

            GameObject door = Platform("StormDoor", new Vector2(151.5f, 14f), new Vector2(1f, 8f), Crystal, new Vector2(0f, 5f), 3f);
            var lockGo = new GameObject("StormHeartLock");
            lockGo.transform.SetParent(_level, false);
            var puzzleLock = lockGo.AddComponent<PuzzleLock>();
            SetRefs(puzzleLock, "_inputs", runes);
            SetRefs(puzzleLock, "_linkedPlatforms", door.GetComponent<MovingPlatform>());

            // The cloud family waiting at the end.
            GameObject family = Visual(_level, "CloudFamily", new Vector2(157f, 13f), new Vector2(4f, 2f), Cloud);
            PointLight(_level, new Vector2(157f, 13f), new Color(1f, 0.95f, 0.85f), 1f, 7f, true);
            family.GetComponent<SpriteRenderer>().sprite = _clouds;
            family.transform.localScale = new Vector3(0.5f, 0.6f, 1f);
            Sign(157f, 16f, "THE END (for now)\nNim reunites with its cloud family!");
            Box("RightWall", new Vector2(162.5f, 20f), new Vector2(1f, 20f), Rock);
        }

        private static void BuildFallZone()
        {
            var go = new GameObject("FallZone");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2(78f, -14f);
            Trigger(go, new Vector2(220f, 2f), Vector2.zero);
            AddHazard(go, KindFall, ElWater, false);
        }

        // ================================================================== Piece builders

        private static Flame BuildFlame(string name, Vector2 pos, bool startLit, bool blocker, float burnDuration)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_level, false);
            go.transform.position = pos;
            Trigger(go, new Vector2(1f, 1.6f), new Vector2(0f, 0.8f));

            if (!blocker) Visual(go.transform, "Bowl", new Vector2(0f, 0.25f), new Vector2(1f, 0.5f), Dark);
            GameObject flameSprite = Visual(go.transform, "FlameSprite",
                blocker ? new Vector2(0f, 0.8f) : new Vector2(0f, 0.85f),
                blocker ? new Vector2(0.8f, 1.6f) : new Vector2(0.6f, 0.7f), FireCol, null, 2);

            var lit = new System.Collections.Generic.List<GameObject> { flameSprite };
            lit.Add(PointLight(go.transform, new Vector2(0f, 1f), new Color(1f, 0.62f, 0.3f),
                blocker ? 1.3f : 1.1f, blocker ? 5f : 4f, true).gameObject);
            if (blocker)
            {
                var block = new GameObject("Blocker");
                block.transform.SetParent(go.transform, false);
                var bc = block.AddComponent<BoxCollider2D>();
                bc.size = new Vector2(0.6f, 7f);
                bc.offset = new Vector2(0f, 3.5f);
                lit.Add(block);

                var heat = new GameObject("Heat");
                heat.transform.SetParent(go.transform, false);
                Trigger(heat, new Vector2(1.3f, 2f), new Vector2(0f, 1f));
                AddHazard(heat, KindElement, ElFire, false);
                lit.Add(heat);
            }

            var flame = go.AddComponent<Flame>();
            Set(flame, "_startLit", p => p.boolValue = startLit);
            Set(flame, "_burnDuration", p => p.floatValue = burnDuration);
            SetRefs(flame, "_litObjects", lit.ToArray());
            return flame;
        }

        private static void BuildLavaTile(Vector2 pos)
        {
            var go = new GameObject("CoolableLava");
            go.transform.SetParent(_level, false);
            go.transform.position = pos;
            Trigger(go, Vector2.one, Vector2.zero);

            var hot = new GameObject("Hot");
            hot.transform.SetParent(go.transform, false);
            Visual(hot.transform, "Lava", Vector2.zero, Vector2.one, FireCol);
            Trigger(hot, Vector2.one, Vector2.zero);
            AddHazard(hot, KindElement, ElFire, true);
            PointLight(hot.transform, new Vector2(0f, 0.6f), new Color(1f, 0.5f, 0.2f), 0.9f, 2.2f, true);

            var cool = new GameObject("Cool") { layer = _groundLayer };
            cool.transform.SetParent(go.transform, false);
            Visual(cool.transform, "Stone", Vector2.zero, Vector2.one, Rock);
            cool.AddComponent<BoxCollider2D>().size = Vector2.one;

            var lava = go.AddComponent<CoolableLava>();
            SetRefs(lava, "_hotObjects", hot);
            SetRefs(lava, "_coolObjects", cool);
        }

        private static Updraft BuildUpdraft(Vector2 center, Vector2 size)
        {
            var go = new GameObject("Updraft");
            go.transform.SetParent(_level, false);
            go.transform.position = center;
            Trigger(go, size, Vector2.zero);

            GameObject wind = Visual(go.transform, "WindVisual", Vector2.zero, size, new Color(Cloud.r, Cloud.g, Cloud.b, 0.3f));
            var air = new GameObject("AirHazard");
            air.transform.SetParent(go.transform, false);
            Trigger(air, size, Vector2.zero);
            AddHazard(air, KindElement, ElAir, false);

            var updraft = go.AddComponent<Updraft>();
            Set(updraft, "_activeOnStart", p => p.boolValue = false);
            SetRefs(updraft, "_activeObjects", wind, air);
            return updraft;
        }

        private static void BuildWindGust(Vector2 center, Vector2 size)
        {
            var go = new GameObject("WindGust");
            go.transform.SetParent(_level, false);
            go.transform.position = center;
            Trigger(go, size, Vector2.zero);

            GameObject wind = Visual(go.transform, "WindVisual", Vector2.zero, size, new Color(Cloud.r, Cloud.g, Cloud.b, 0.25f));
            var air = new GameObject("AirHazard");
            air.transform.SetParent(go.transform, false);
            Trigger(air, size, Vector2.zero);
            AddHazard(air, KindElement, ElAir, false);

            var gust = go.AddComponent<WindGust>();
            SetRefs(gust, "_blowingObjects", wind, air);
        }

        private static GameObject Platform(string name, Vector2 center, Vector2 size, Color color, Vector2 offset, float speed)
        {
            GameObject go = Box(name, center, size, color);
            go.AddComponent<Rigidbody2D>();
            var mp = go.AddComponent<MovingPlatform>();
            Set(mp, "_offset", p => p.vector2Value = offset);
            Set(mp, "_speed", p => p.floatValue = speed);
            return go;
        }

        private static GameObject Leaf(Transform parent, Vector2 worldPos)
        {
            GameObject leaf = Box("Leaf", worldPos, new Vector2(1.3f, 0.25f), Nature, parent: parent);
            leaf.GetComponent<BoxCollider2D>().usedByEffector = true;
            leaf.AddComponent<PlatformEffector2D>().useOneWay = true;
            return leaf;
        }

        private static void Checkpoint(float x, float groundY)
        {
            var go = new GameObject("Checkpoint");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2(x, groundY);
            Trigger(go, new Vector2(1f, 2f), new Vector2(0f, 1f));
            Visual(go.transform, "Flag", new Vector2(0f, 0.6f), new Vector2(0.15f, 1.2f), Sand);
            PointLight(go.transform, new Vector2(0f, 1.2f), Sand, 0.6f, 1.8f, true);
            go.AddComponent<Cloudfall.Core.Checkpoint>();
        }

        private static void AddHazard(GameObject go, int kind, int element, bool harmsAll)
        {
            var hazard = go.AddComponent<Hazard>();
            Set(hazard, "_kind", p => p.enumValueIndex = kind);
            Set(hazard, "_element", p => p.enumValueIndex = element);
            Set(hazard, "_harmsAllForms", p => p.boolValue = harmsAll);
        }

        // ================================================================== Primitives

        /// <summary>Solid ground from <paramref name="bottom"/> up to <paramref name="top"/>, with a grass strip.</summary>
        private static void Ground(float x0, float x1, float top, float bottom = -8f, bool decorate = true)
        {
            var size = new Vector2(x1 - x0, top - bottom);
            GameObject g = Box("Ground", new Vector2((x0 + x1) * 0.5f, (top + bottom) * 0.5f), size, EarthCol);

            // Swap the flat box for tiled dirt with a grassy fringe poking 3 px above the surface.
            var dirt = g.transform.Find("Sprite").GetComponent<SpriteRenderer>();
            dirt.transform.localScale = Vector3.one;
            dirt.color = Color.white;
            dirt.sprite = _dirt;
            dirt.drawMode = SpriteDrawMode.Tiled;
            dirt.size = size;

            var grass = new GameObject("Grass").AddComponent<SpriteRenderer>();
            grass.transform.SetParent(g.transform, false);
            grass.transform.localPosition = new Vector3(0f, size.y * 0.5f + 3f / 16f - 0.25f, 0f);
            grass.sprite = _grass;
            grass.drawMode = SpriteDrawMode.Tiled;
            grass.size = new Vector2(size.x, 0.5f);
            grass.sortingOrder = 1;

            if (decorate) Decorate(x0, x1, top);
        }

        /// <summary>A coloured rectangle with a solid BoxCollider2D on the Ground layer.</summary>
        private static GameObject Box(string name, Vector2 center, Vector2 size, Color color, Transform parent = null)
        {
            var go = new GameObject(name) { layer = _groundLayer };
            go.transform.SetParent(parent != null ? parent : _level, false);
            go.transform.position = center;
            Visual(go.transform, "Sprite", Vector2.zero, size, color);
            go.AddComponent<BoxCollider2D>().size = size;
            return go;
        }

        /// <summary>A sprite-only child (no collider), scaled to <paramref name="size"/>.</summary>
        private static GameObject Visual(Transform parent, string name, Vector2 localPos, Vector2 size, Color color,
            Sprite sprite = null, int order = 0)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite != null ? sprite : _square;
            sr.color = color;
            sr.sortingOrder = order;
            return go;
        }

        private static void Trigger(GameObject go, Vector2 size, Vector2 offset)
        {
            var c = go.AddComponent<BoxCollider2D>();
            c.isTrigger = true;
            c.size = size;
            c.offset = offset;
        }

        private static void Sign(float x, float y, string text, float size = 4f)
        {
            var go = new GameObject("Sign");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector3(x, y, 0f);
            var t = go.AddComponent<TextMeshPro>();
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.Center;
            t.color = Ink;
            t.rectTransform.sizeDelta = new Vector2(16f, 4f);
            t.sortingOrder = 20;
        }

        private static TextMeshProUGUI UIText(Transform parent, string name, string text, float size,
            TextAlignmentOptions align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(20f, 20f);
            rt.offsetMax = new Vector2(-20f, -20f);
            return t;
        }

        // ================================================================== Assets

        private static void MakeSprites()
        {
            Directory.CreateDirectory(GeneratedDir);
            Color32[] square = SquarePixels();
            _square = MakeSprite("square", square, new Vector2(0.5f, 0.5f));
            _squareBottom = MakeSprite("square_bottom", square, new Vector2(0.5f, 0f));
            _nim = MakeSprite("nim", NimPixels(), new Vector2(0.5f, 0f));
            _nimBody = MakeSprite("nim_body", NimPixels(eyes: false), new Vector2(0.5f, 0f));
        }

        private static Sprite MakeSprite(string name, Color32[] pixels, Vector2 pivot)
        {
            string path = $"{GeneratedDir}/{name}.png";
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            var s = new TextureImporterSettings();
            importer.ReadTextureSettings(s);
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = pivot;
            s.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(s);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Color32[] SquarePixels()
        {
            var px = new Color32[256];
            var edge = new Color32(215, 215, 215, 255);
            var fill = new Color32(255, 255, 255, 255);
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                px[y * 16 + x] = (x == 0 || y == 0 || x == 15 || y == 15) ? edge : fill;
            return px;
        }

        /// <summary>Nim, a little cloud with eyes and pink cheeks (row 0 = top).</summary>
        private static Color32[] NimPixels(bool eyes = true)
        {
            string[] art =
            {
                "................",
                "................",
                "................",
                "................",
                "......####......",
                "....########....",
                "...##########...",
                "..############..",
                ".##############.",
                ".###oo####oo###.",
                ".###oo####oo###.",
                ".##pp######pp##.",
                ".##############.",
                "..############..",
                "..############..",
                "...----------...",
            };
            var white = new Color32(255, 255, 255, 255);
            var shade = new Color32(0xc9, 0xd6, 0xe6, 255);
            var eye = new Color32(0x3b, 0x4a, 0x8c, 255);
            var pink = new Color32(0xf4, 0xa6, 0xb8, 255);
            var clear = new Color32(0, 0, 0, 0);
            var px = new Color32[256];
            for (int row = 0; row < 16; row++)
            for (int x = 0; x < 16; x++)
            {
                char c = art[row][x];
                Color32 col = c == '#' ? white : c == '-' ? shade : c == 'o' ? (eyes ? eye : white) : c == 'p' ? pink : clear;
                px[(15 - row) * 16 + x] = col; // texture rows go bottom → top
            }
            return px;
        }

        private static PlayerMovementSettings MakeMovementSettings()
        {
            string dir = Root + "/ScriptableObjects";
            string path = dir + "/PlayerMovementSettings.asset";
            var s = AssetDatabase.LoadAssetAtPath<PlayerMovementSettings>(path);
            if (s == null)
            {
                Directory.CreateDirectory(dir);
                s = ScriptableObject.CreateInstance<PlayerMovementSettings>();
                AssetDatabase.CreateAsset(s, path);
            }
            s.groundLayers = 1 << _groundLayer;
            EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            return s;
        }

        private static PhysicsMaterial2D MakeNoFrictionMaterial()
        {
            string dir = Root + "/Art/Physics";
            string path = dir + "/NoFriction.physicsMaterial2D";
            var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (mat != null) return mat;
            Directory.CreateDirectory(dir);
            mat = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static int EnsureLayer(string layerName)
        {
            int existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0) return existing;

            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            for (int i = 8; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(slot.stringValue)) continue;
                slot.stringValue = layerName;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
            Debug.LogWarning($"No free layer slot for '{layerName}', using Default.");
            return 0;
        }

        // ================================================================== SerializedObject helpers

        private static void Set(Object target, string field, Action<SerializedProperty> apply)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogWarning($"TestLevelBuilder: field '{field}' not found on {target.GetType().Name}.");
                return;
            }
            apply(p);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRef(Object target, string field, Object value) =>
            Set(target, field, p => p.objectReferenceValue = value);

        private static void SetRefs(Object target, string field, params Object[] values) =>
            Set(target, field, p =>
            {
                p.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++)
                    p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            });

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }
    }
}

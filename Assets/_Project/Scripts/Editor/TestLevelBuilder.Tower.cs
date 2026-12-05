using System.Collections.Generic;
using Cloudfall.Core;
using Cloudfall.Elements;
using Cloudfall.Player;
using Cloudfall.Puzzles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Cloudfall.EditorTools
{
    /// <summary>
    /// Menu: Cloudfall → Build Tower Level (main game).
    ///
    /// The team's level plan: one vertical tower, 20 blocks wide (exactly one 320 px screen) and
    /// 40 blocks tall. Nim fell from the storm cloud and climbs back up through nine bands:
    ///
    ///   y 33–40  Level 4 (final): the Storm Heart, all four powers, four element runes
    ///   y 30–33  Power 4 practice: Air (double jump)
    ///   y 24–30  Level 3: Water + Earth + Fire (lava, stomp tunnel, two braziers → updraft)
    ///   y 21–24  Power 3 practice: Fire (burn the thorns)
    ///   y 15–21  Level 2: Water + Earth (mud puddle, stomp tunnel, vine ladder)
    ///   y 12–15  Power 2 practice: Earth (stone block on a plate opens the hatch)
    ///   y  6–12  Level 1: Water (douse the fire, fill the basin → lift)
    ///   y  3– 6  Power 1 practice: Water (grow the vine)
    ///   y  0– 3  Tutorial (move, jump)
    ///   y 40+    The roof: Nim's cloud family and the ending
    ///
    /// Every band's exit is a gap in the floor above, alternating right/left, so the path zig-zags.
    /// Nim starts with no powers; an orb in each practice band unlocks the next one.
    /// </summary>
    public static partial class TestLevelBuilder
    {
        private const string TowerScenePath = Root + "/Scenes/Tower.unity";
        private const float SignSize = 2.4f;

        [MenuItem("Cloudfall/Build Tower Level (main game)", priority = 0)]
        public static void BuildTower()
        {
            _dryDecor = false;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            _groundLayer = EnsureLayer("Ground");
            int playerLayer = EnsureLayer("Player");
            MakeSprites();
            MakeArtSprites();
            MakeUnlitMaterial();
            PlayerMovementSettings settings = MakeMovementSettings();
            PhysicsMaterial2D noFriction = MakeNoFrictionMaterial();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _level = new GameObject("Level").transform;

            _bubbleClampX = new Vector2(0.2f, 19.8f); // keep speech bubbles inside the tower
            GameObject player = BuildPlayer(settings, noFriction, playerLayer, new Vector2(4f, 0.05f), allPowers: false);

            // 20 blocks wide at 16:9 = orthographic size 5.625 (exactly 320×180 px of 16 px blocks).
            Camera cam = BuildCamera(player.transform);
            cam.orthographicSize = 5.625f;
            cam.transform.position = new Vector3(10f, 5f, -10f);
            var follow = cam.GetComponent<CameraFollow>();
            Set(follow, "_lockX", p => p.boolValue = true);
            Set(follow, "_lockedX", p => p.floatValue = 10f);
            Set(follow, "_clampY", p => p.boolValue = true);
            Set(follow, "_minY", p => p.floatValue = 5f);
            Set(follow, "_maxY", p => p.floatValue = 40.4f);

            var globalLight = BuildGlobalLight();
            BuildPostProcessing(cam);
            BuildBackground(cam.transform, tower: true);
            BuildUI();

            BuildTowerShell();
            BuildTutorial();
            BuildWaterPractice();
            BuildLevel1();
            BuildEarthPractice();
            BuildLevel2();
            BuildFirePractice();
            BuildLevel3();
            BuildAirPractice();
            BuildLevel4();
            BuildRoof();

            BuildTowerCritters();
            BuildRunStats("tower", parSeconds: 300f, parPoofs: 10);
            BuildTowerAmbience();
            BuildAtmosphere(cam, globalLight, new (string, float, string, string, string, float)[]
            {
                //  name      startY  sky       horizon   light     intensity
                ("Meadow",    0f,    "9fcfdf", "f1d492", "fff6e8", 1.00f),
                ("Water",     3f,    "8cc6d9", "cdeaf0", "e8f6ff", 0.97f),
                ("Earth",     12f,   "a7b9a0", "e6d7a8", "f3ead8", 0.86f),
                ("Fire",      21f,   "e0a27a", "ffcf8a", "ffd9b0", 0.72f),
                ("Air",       30f,   "bfe3f2", "ffffff", "f4fbff", 1.05f),
                ("Storm",     33.5f, "6f6aa6", "f2a6c0", "c9c3ff", 0.62f),
                ("Home",      40f,   "f6c79a", "ffe2b8", "fff0dc", 1.00f),
            }, useY: true, blend: 1.5f);

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(TowerScenePath));
            EditorSceneManager.SaveScene(scene, TowerScenePath);
            AddSceneToBuild(TowerScenePath);
            Selection.activeGameObject = player;
            Debug.Log($"Cloudfall tower built: {TowerScenePath}. Press Play and climb!");
        }

        private static void AddSceneToBuild(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == path);
            scenes.Insert(0, new EditorBuildSettingsScene(path, true)); // first scene = the one the game starts in
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ================================================================== Bands (bottom → top)

        private static void BuildTowerShell()
        {
            Ground(0f, 1f, 46f, -8f, decorate: false);   // left wall
            Ground(19f, 20f, 46f, -8f, decorate: false); // right wall
            Ground(1f, 19f, 0f, -8f);                    // bottom of the tower
        }

        /// <summary>y 0–3: walk and jump. Exit: gap on the right.</summary>
        private static void BuildTutorial()
        {
            AreaTitle(1f, 19f, 0f, 3f, "Cloudfall", "A storm cloud fragment fell to the ground. Climb back home!");
            Checkpoint(3f, 0f);
            Sign(6f, 1.6f, "A / D  to move", SignSize);
            Ground(7f, 9f, 1f, 0f, decorate: false);          // first step
            Wisp(8f, 1.8f);
            Sign(12.5f, 1.3f, "SPACE  to jump\n(hold for higher)", SignSize);
            Ground(15f, 17.5f, 1.5f, 0f, decorate: false);    // step under the exit
            Floor(3f, 1f, 15f);                               // exit gap: x 15–19
        }

        /// <summary>y 3–6: Water orb, grow a vine past the lip. Exit: gap on the left.</summary>
        private static void BuildWaterPractice()
        {
            AreaTitle(1f, 19f, 3f, 6f, "Power 1 · Water", "J shoots water");
            Checkpoint(13.5f, 3f);
            Orb(11f, 3.9f, ElWater, Water);
            Sign(8f, 4.7f, "Water the seed to grow a vine", SignSize);
            VineSeed(2.5f, 3f, new Vector2(2.5f, 4.6f), new Vector2(2.4f, 7.4f));
            Floor(6f, 4f, 19f);                               // exit gap: x 1–4
            Ground(4f, 5.5f, 7f, 6f, decorate: false);        // lip: too high to jump without the vine
        }

        /// <summary>y 6–12, Level 1 (Water): douse the fire, fill the basin, ride the lift. Exit: right.</summary>
        private static void BuildLevel1()
        {
            AreaTitle(5.5f, 19f, 6f, 12f, "Level 1", "Splash & Sprout");
            Checkpoint(7f, 6f);
            Floor(9.5f, 1f, 3f);                              // little ledge with a wisp
            Wisp(2f, 10.3f);
            Sign(8.5f, 10f, "Water form + fire = steam!\nDouse it from a distance", SignSize);
            BuildFlame("FireWall", new Vector2(10f, 6f), startLit: true, blocker: true, burnDuration: 0f);
            GameObject lift = Platform("Lift", new Vector2(17f, 6.25f), new Vector2(3f, 0.5f), Sand, new Vector2(0f, 6.5f), 2.2f);
            Basin(13f, 6f, lift.GetComponent<MovingPlatform>());
            Sign(14.5f, 8.6f, "Fill the basin\nto raise the lift", SignSize);
            Floor(12f, 1f, 15f);                              // exit gap: x 15–19 (the lift rises through it)
        }

        /// <summary>y 12–15: Earth orb. A stone block on the plate slides the hatch open. Exit: left.</summary>
        private static void BuildEarthPractice()
        {
            AreaTitle(1f, 19f, 12f, 15f, "Power 2 · Earth", "J on the ground: stone block · J in the air: STOMP");
            Checkpoint(13.5f, 12f);
            Orb(11f, 12.9f, ElEarth, Nature);
            GameObject hatch = Platform("Hatch", new Vector2(2.5f, 14.75f), new Vector2(3f, 0.5f), Rock, new Vector2(-3.2f, 0f), 4f);
            hatch.transform.Find("Sprite").GetComponent<SpriteRenderer>().sortingOrder = -1; // slides behind the wall
            Plate(8f, 12f, PlateStoneOnly, hatch.GetComponent<MovingPlatform>());
            Sign(7.5f, 14.0f, "Summon a stone block onto the plate", SignSize);
            Ground(1f, 2.5f, 13.5f, 12f, decorate: false);    // step under the hatch
            Floor(15f, 4f, 19f);                              // exit gap: x 1–4 (under the hatch)
        }

        /// <summary>y 15–21, Level 2 (Water + Earth): mud puddle, stomp tunnel, vine ladder. Exit: right.</summary>
        private static void BuildLevel2()
        {
            AreaTitle(4f, 19f, 15f, 21f, "Level 2", "The Muddy Tunnel");
            Checkpoint(4.7f, 15f);
            Puddle(5f, 7.5f, 15f);
            Sign(6.2f, 17.6f, "EARTH form turns to mud in water!\nCross as WATER, then STOMP the wall", SignSize);
            for (int i = 0; i < 5; i++) CrackedBlock(10f, 15.5f + i);   // stomp beside it: the bottom two break
            VineSeed(17.2f, 15f, new Vector2(17.2f, 16.7f), new Vector2(16.0f, 18.2f), new Vector2(17.2f, 19.7f));
            Wisp(13f, 19.8f);
            Floor(21f, 1f, 15f);                              // exit gap: x 15–19 (the vine climbs through it)
        }

        /// <summary>y 21–24: Fire orb, burn the thorn wall. Exit: left.</summary>
        private static void BuildFirePractice()
        {
            _dryDecor = true;
            AreaTitle(1f, 19f, 21f, 24f, "Power 3 · Fire", "J throws a spark");
            Checkpoint(13.5f, 21f);
            Orb(12f, 21.9f, ElFire, FireCol);
            for (int i = 0; i < 3; i++) Thorns(6.5f, 21.5f + i);
            Sign(10f, 23f, "Burn the thorns!", SignSize);
            Ground(1f, 2.5f, 22.5f, 21f, decorate: false);    // step under the exit
            // Floor 24 (exit gap x 1–4) is built by Level 3, which puts lava in it.
        }

        /// <summary>
        /// y 24–30, Level 3 (Water + Earth + Fire): light brazier A, cool the lava, stomp the tunnel,
        /// light brazier B → the updraft starts. Ride it as anything but FIRE. Exit: right.
        /// </summary>
        private static void BuildLevel3()
        {
            AreaTitle(4f, 19f, 24f, 30f, "Level 3", "Ember Steps");
            Floor(24f, 4f, 8f);
            Floor(24f, 14f, 19f);
            for (int i = 0; i < 6; i++) BuildLavaTile(new Vector2(8.5f + i, 23.5f));
            Box("LavaBed", new Vector2(11f, 22.75f), new Vector2(6f, 0.5f), Rock); // so jumping in the band below can't touch the lava
            Checkpoint(5f, 24f);
            Checkpoint(18.4f, 24f);

            Flame a = BuildFlame("BrazierA", new Vector2(6f, 24f), startLit: false, blocker: false, burnDuration: 25f);
            Sign(7f, 27.6f, "Light both braziers (they burn out!)\nCool the lava with WATER to cross", SignSize);
            for (int i = 0; i < 5; i++) CrackedBlock(15.5f, 24.5f + i);  // tunnel to brazier B
            Flame b = BuildFlame("BrazierB", new Vector2(17.5f, 24f), startLit: false, blocker: false, burnDuration: 25f);
            Wisp(11f, 26.6f);

            Updraft updraft = BuildUpdraft(new Vector2(17.5f, 29.25f), new Vector2(3f, 7.5f));
            var lockGo = new GameObject("BrazierLock");
            lockGo.transform.SetParent(_level, false);
            var puzzleLock = lockGo.AddComponent<PuzzleLock>();
            SetRefs(puzzleLock, "_inputs", a, b);
            SetRefs(puzzleLock, "_linkedUpdrafts", updraft);
            Sign(12f, 29f, "Don't ride the wind as FIRE form!", SignSize);
            _dryDecor = false;
            Floor(30f, 1f, 15f);                              // exit gap: x 15–19 (the updraft)
        }

        /// <summary>y 30–33: Air orb, double jump over the lip. Exit: left.</summary>
        private static void BuildAirPractice()
        {
            AreaTitle(1f, 19f, 30f, 33f, "Power 4 · Air", "Double jump · hold SPACE to glide · J: gust / dash");
            Checkpoint(13.5f, 30f);
            Orb(11f, 30.9f, ElAir, Cloud);
            Sign(7f, 31.9f, "Double jump up to the left", SignSize);
            Floor(33f, 4f, 19f);                              // exit gap: x 1–4
            Ground(4f, 5.5f, 34.5f, 33f, decorate: false);    // lip: only a double jump clears it
        }

        /// <summary>
        /// y 33–40, Level 4 (all powers): crystal spikes, wind, and four runes (Water, Earth, Fire, Air).
        /// All four awake → the storm hatch opens and an updraft carries Nim to the roof.
        /// </summary>
        private static void BuildLevel4()
        {
            AreaTitle(5.5f, 19f, 33f, 40f, "Level 4", "The Storm Heart");
            Checkpoint(4.75f, 34.5f);
            Sign(9.5f, 38.4f, "Wake every rune with its element", SignSize);

            for (int i = 0; i < 2; i++) CrystalSpikes(6.5f + i, 33f);
            Sign(7f, 35.6f, "Crystals are EARTH:\nAIR form can't touch them", SignSize * 0.8f);

            var runes = new List<ElementSwitch>
            {
                Rune(12f, 33f, ElWater, Water),
                Rune(14f, 33f, ElEarth, Nature),
            };
            // Mezzanine (one-way) over the wind tunnel, with the Fire and Air runes.
            GameObject shelf = Box("Shelf", new Vector2(16.75f, 36.5f), new Vector2(4.5f, 0.25f), Sand);
            shelf.GetComponent<BoxCollider2D>().usedByEffector = true;
            shelf.AddComponent<PlatformEffector2D>().useOneWay = true;
            runes.Add(Rune(15.5f, 36.625f, ElFire, FireCol));
            runes.Add(Rune(18f, 36.625f, ElAir, Cloud));
            WindGust gust = BuildWindGustTower(new Vector2(16.75f, 34.6f), new Vector2(4.5f, 3.2f));
            Wisp(18.2f, 38.9f);

            // The storm hatch and the final updraft.
            Floor(40f, 1f, 8f);
            Floor(40f, 12f, 19f);
            GameObject hatch = Platform("StormHatch", new Vector2(10f, 39.75f), new Vector2(4f, 0.5f), Crystal, new Vector2(4.2f, 0f), 3f);
            hatch.transform.Find("Sprite").GetComponent<SpriteRenderer>().sortingOrder = -1;
            PointLight(hatch.transform, Vector2.zero, Crystal, 0.8f, 2.5f, true);
            Updraft final = BuildUpdraft(new Vector2(10f, 37.5f), new Vector2(3f, 9f));

            var lockGo = new GameObject("StormHeartLock");
            lockGo.transform.SetParent(_level, false);
            var puzzleLock = lockGo.AddComponent<PuzzleLock>();
            SetRefs(puzzleLock, "_inputs", runes.ToArray());
            SetRefs(puzzleLock, "_linkedPlatforms", hatch.GetComponent<MovingPlatform>());
            SetRefs(puzzleLock, "_linkedUpdrafts", final);
            SetRefs(puzzleLock, "_windsToCalm", gust);
        }

        /// <summary>y 40+: the roof in the golden sky, where Nim's cloud family waits.</summary>
        private static void BuildRoof()
        {
            // Family: big versions of Nim's own sprite.
            GameObject parentCloud = Visual(_level, "FamilyBig", new Vector2(15.5f, 40f), new Vector2(3.2f, 3.2f), Hex("dfe6f2"), _nim, 5);
            Visual(_level, "FamilyMid", new Vector2(18f, 40f), new Vector2(2.2f, 2.2f), Hex("e9eef7"), _nim, 5);
            Visual(_level, "FamilySmall", new Vector2(13.4f, 40f), new Vector2(1.5f, 1.5f), Color.white, _nim, 5);
            parentCloud.GetComponent<SpriteRenderer>().flipX = true;
            PointLight(_level, new Vector2(15.5f, 41.5f), new Color(1f, 0.93f, 0.8f), 1.1f, 7f, true);
            Sign(15.5f, 44.4f, "Home!", 4f);

            var end = new GameObject("Ending");
            end.transform.SetParent(_level, false);
            end.transform.position = new Vector2(15.5f, 41.5f);
            Trigger(end, new Vector2(7f, 3f), Vector2.zero);
            end.AddComponent<EndingTrigger>();
        }

        /// <summary>The locals Nim meets on the way up: each gives a hint first, then a bit of chat.</summary>
        private static void BuildTowerCritters()
        {
            Critter("Frog", 11.3f, 6f, _frog,
                "Ribbit! That fire's been hogging my pond for weeks.",
                "Fill the big bowl and the lift goes up. Frogs know things.",
                "You're a cloud? Rain on me sometime!");
            Critter("Mole", 5f, 12f, _mole,
                "Psst. Plates like heavy things.",
                "Stones are heavy. Just saying.",
                "Up there? Too bright. I'll stay down here, thanks.");
            Critter("Salamander", 7.3f, 24f, _salamander,
                "Braziers get sleepy. Light both before they nod off!",
                "Lava hates water. Splash it and it turns to stone... for a bit.",
                "Careful in the wind if you're all fiery. Trust me.");
            Critter("Bird", 7.5f, 30f, _bird,
                "Two flaps! Jump, then jump again in the air.",
                "Hold jump while falling to float, like a feather.",
                "Your family? Big grumpy cloud, right at the top. They've been looking for you.");
        }

        private static void BuildTowerAmbience()
        {
            var root = new GameObject("Ambience").transform;
            Ambient(root, new Vector2(10f, 3f), new Vector2(18f, 6f), Fx.AmbientKind.Fireflies);
            Ambient(root, new Vector2(10f, 9f), new Vector2(18f, 6f), Fx.AmbientKind.Leaves);
            Ambient(root, new Vector2(10f, 16.5f), new Vector2(18f, 9f), Fx.AmbientKind.Motes);
            Ambient(root, new Vector2(10f, 25.5f), new Vector2(18f, 9f), Fx.AmbientKind.Embers);
            Ambient(root, new Vector2(10f, 31.5f), new Vector2(18f, 3f), Fx.AmbientKind.Wisps);
            Ambient(root, new Vector2(10f, 36.5f), new Vector2(18f, 7f), Fx.AmbientKind.Motes);
            Ambient(root, new Vector2(10f, 43f), new Vector2(20f, 6f), Fx.AmbientKind.Wisps);
        }

        // ================================================================== Tower pieces

        /// <summary>A thin (half-block) floor whose top surface is at <paramref name="y"/>.</summary>
        private static void Floor(float y, float x0, float x1) => Ground(x0, x1, y, y - 0.5f);

        private static void AreaTitle(float x0, float x1, float y0, float y1, string title, string subtitle)
        {
            var go = new GameObject($"AreaTitle_{title}");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f);
            Trigger(go, new Vector2(x1 - x0, y1 - y0), Vector2.zero);
            var t = go.AddComponent<AreaTitleTrigger>();
            Set(t, "_title", p => p.stringValue = title);
            Set(t, "_subtitle", p => p.stringValue = subtitle);
        }

        private static void Orb(float x, float y, int element, Color color)
        {
            var go = new GameObject($"Orb_{(ElementType)element}");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2(x, y);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.55f;
            var visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            Visual(visual, "Orb", Vector2.zero, new Vector2(0.8f, 0.8f), color, _orb, 12);
            PointLight(go.transform, Vector2.zero, color, 1.3f, 3.2f, true);
            var orb = go.AddComponent<ElementOrb>();
            Set(orb, "_element", p => p.enumValueIndex = element);
            SetRef(orb, "_visual", visual);
        }

        private static void Wisp(float x, float y)
        {
            var go = new GameObject("CloudWisp");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2(x, y);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            var visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            visual.localPosition = new Vector3(0f, -0.3f, 0f);
            Visual(visual, "Cloud", Vector2.zero, new Vector2(0.6f, 0.6f), Color.white, _nim, 12);
            PointLight(go.transform, Vector2.zero, Color.white, 0.6f, 1.6f, true);
            var wisp = go.AddComponent<CloudWisp>();
            SetRef(wisp, "_visual", visual);
        }

        private static void VineSeed(float x, float groundY, params Vector2[] leaves)
        {
            var seed = new GameObject("VineSeed");
            seed.transform.SetParent(_level, false);
            seed.transform.position = new Vector2(x, groundY);
            Trigger(seed, new Vector2(0.8f, 0.8f), new Vector2(0f, 0.4f));
            GameObject seedSprite = Visual(seed.transform, "Seed", new Vector2(0f, 0.3f), new Vector2(0.6f, 0.6f), EarthCol);
            var parts = new List<Object>();
            foreach (Vector2 leaf in leaves) parts.Add(Leaf(seed.transform, leaf));
            var vine = seed.AddComponent<Cloudfall.Puzzles.VineSeed>();
            SetRefs(vine, "_vineParts", parts.ToArray());
            SetRef(vine, "_seedRenderer", seedSprite.GetComponent<SpriteRenderer>());
        }

        private static void Basin(float x, float groundY, MovingPlatform lift)
        {
            var basin = new GameObject("WaterBasin") { layer = _groundLayer };
            basin.transform.SetParent(_level, false);
            basin.transform.position = new Vector2(x, groundY);
            var c = basin.AddComponent<BoxCollider2D>();
            c.size = new Vector2(1.6f, 1f);
            c.offset = new Vector2(0f, 0.5f);
            Visual(basin.transform, "Bowl", new Vector2(0f, 0.5f), new Vector2(1.6f, 1f), Rock);
            GameObject level = Visual(basin.transform, "WaterLevel", new Vector2(0f, 0.15f), new Vector2(1.3f, 0.75f), Water, _squareBottom, 1);
            var comp = basin.AddComponent<WaterBasin>();
            SetRef(comp, "_waterLevelVisual", level.transform);
            SetRefs(comp, "_linkedPlatforms", lift);
        }

        private static void Plate(float x, float groundY, int activator, MovingPlatform target)
        {
            var plate = new GameObject("PressurePlate");
            plate.transform.SetParent(_level, false);
            plate.transform.position = new Vector2(x, groundY);
            Trigger(plate, new Vector2(1.2f, 0.4f), new Vector2(0f, 0.2f));
            GameObject visual = Visual(plate.transform, "PlateVisual", new Vector2(0f, 0.1f), new Vector2(1.2f, 0.2f), Sand);
            var comp = plate.AddComponent<PressurePlate>();
            Set(comp, "_activatedBy", p => p.enumValueIndex = activator);
            SetRef(comp, "_plateVisual", visual.transform);
            SetRefs(comp, "_linkedPlatforms", target);
        }

        /// <summary>A shallow swampy puddle: harmless, except EARTH form melts into mud.</summary>
        private static void Puddle(float x0, float x1, float groundY)
        {
            var go = new GameObject("SwampPuddle");
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2((x0 + x1) * 0.5f, groundY);
            Visual(go.transform, "Water", new Vector2(0f, 0.16f), new Vector2(x1 - x0, 0.32f), new Color(0.43f, 0.65f, 0.6f, 0.9f), null, 3);
            Trigger(go, new Vector2(x1 - x0, 0.45f), new Vector2(0f, 0.22f));
            AddHazard(go, KindElement, ElWater, false);
            PointLight(go.transform, new Vector2(0f, 0.4f), Water, 0.5f, 2f, false);
        }

        private static void CrackedBlock(float x, float y)
        {
            GameObject block = Box("CrackedBlock", new Vector2(x, y), Vector2.one, Hex("9c826c"));
            block.AddComponent<Cloudfall.Puzzles.CrackedBlock>();
        }

        private static void Thorns(float x, float y)
        {
            GameObject thorns = Box("Thorns", new Vector2(x, y), Vector2.one, Hex("6b7d4f"));
            thorns.AddComponent<BurnableThorns>();
        }

        private static void CrystalSpikes(float x, float groundY)
        {
            var spikes = new GameObject("CrystalSpikes");
            spikes.transform.SetParent(_level, false);
            spikes.transform.position = new Vector2(x, groundY);
            Visual(spikes.transform, "Sprite", new Vector2(0f, 0.3f), new Vector2(0.8f, 0.6f), Crystal);
            Trigger(spikes, new Vector2(0.9f, 0.6f), new Vector2(0f, 0.3f));
            AddHazard(spikes, KindElement, ElEarth, false);
            PointLight(spikes.transform, new Vector2(0f, 0.4f), Crystal, 0.9f, 1.8f, true);
        }

        private static ElementSwitch Rune(float x, float baseY, int element, Color color)
        {
            var rune = new GameObject($"Rune_{(ElementType)element}");
            rune.transform.SetParent(_level, false);
            rune.transform.position = new Vector2(x, baseY);
            var col = rune.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.8f, 1.6f);
            col.offset = new Vector2(0f, 0.8f);
            GameObject off = Visual(rune.transform, "Inactive", new Vector2(0f, 0.8f), new Vector2(0.8f, 1.6f), color * 0.45f + Color.black * 0.55f);
            GameObject on = Visual(rune.transform, "Active", new Vector2(0f, 0.8f), new Vector2(0.8f, 1.6f), color, null, 1);
            GameObject glow = PointLight(rune.transform, new Vector2(0f, 0.9f), color, 1.2f, 3f, true).gameObject;
            var sw = rune.AddComponent<ElementSwitch>();
            Set(sw, "_element", p => p.enumValueIndex = element);
            SetRefs(sw, "_activeObjects", on, glow);
            SetRefs(sw, "_inactiveObjects", off);
            return sw;
        }

        private static WindGust BuildWindGustTower(Vector2 center, Vector2 size)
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
            return gust;
        }
    }
}

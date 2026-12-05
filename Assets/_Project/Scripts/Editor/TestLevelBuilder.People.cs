using Cloudfall.Core;
using Cloudfall.UI;
using Cloudfall.Visuals;
using TMPro;
using UnityEngine;

namespace Cloudfall.EditorTools
{
    /// <summary>
    /// The "people" half of the builder: Nim's expressive eyes, speech bubbles, the friendly critters,
    /// and the competitive bits (run stats object, speedrun HUD).
    /// </summary>
    public static partial class TestLevelBuilder
    {
        private static Sprite _nimBody, _eyeOpen, _eyeClosed, _eyeHappy, _eyeWide, _eyeDizzy, _bubbleBox;
        private static Sprite _frog, _mole, _salamander, _bird;
        private static Vector2 _bubbleClampX = new Vector2(-10000f, 10000f);

        private static readonly Color EyeColor = Hex("3b4a8c");

        // ================================================================== Nim

        private static void AddFace(Transform visual)
        {
            SpriteRenderer left = Eye(visual, "LeftEye", -0.1875f);
            SpriteRenderer right = Eye(visual, "RightEye", 0.1875f);
            var face = visual.gameObject.AddComponent<NimFace>();
            SetRef(face, "_leftEye", left);
            SetRef(face, "_rightEye", right);
            SetRef(face, "_open", _eyeOpen);
            SetRef(face, "_closed", _eyeClosed);
            SetRef(face, "_happy", _eyeHappy);
            SetRef(face, "_wide", _eyeWide);
            SetRef(face, "_dizzy", _eyeDizzy);
        }

        private static SpriteRenderer Eye(Transform visual, string name, float x)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(visual, false);
            sr.transform.localPosition = new Vector3(x, 0.375f, 0f); // matches the eye pixels in Nim's art
            sr.sprite = _eyeOpen;
            sr.sortingOrder = 11;
            return sr;
        }

        // ================================================================== Speech bubbles

        /// <summary>A bubble at the scene root that follows <paramref name="speaker"/>.</summary>
        private static SpeechBubble CreateBubble(Transform speaker, Vector2 offset)
        {
            var go = new GameObject($"Bubble_{speaker.name}");
            go.transform.position = speaker.position + (Vector3)offset;

            var bg = new GameObject("Background").AddComponent<SpriteRenderer>();
            bg.transform.SetParent(go.transform, false);
            bg.sprite = _bubbleBox;
            bg.drawMode = SpriteDrawMode.Sliced;
            bg.size = new Vector2(2f, 0.8f);
            bg.sharedMaterial = _unlit;
            bg.sortingOrder = 40;

            var text = new GameObject("Text").AddComponent<TextMeshPro>();
            text.transform.SetParent(go.transform, false);
            text.fontSize = 2.2f;
            text.color = Ink;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(6f, 1f);
            text.sortingOrder = 41;

            var bubble = go.AddComponent<SpeechBubble>();
            SetRef(bubble, "_background", bg);
            SetRef(bubble, "_text", text);
            SetRef(bubble, "_follow", speaker);
            Set(bubble, "_offset", p => p.vector2Value = offset);
            Set(bubble, "_clampX", p => p.vector2Value = _bubbleClampX);
            return bubble;
        }

        // ================================================================== Critters

        private static void Critter(string name, float x, float groundY, Sprite sprite, params string[] lines)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_level, false);
            go.transform.position = new Vector2(x, groundY);
            var visual = new GameObject("Visual").AddComponent<SpriteRenderer>();
            visual.transform.SetParent(go.transform, false);
            visual.sprite = sprite;
            visual.sortingOrder = 6;

            var critter = go.AddComponent<Cloudfall.Visuals.Critter>();
            SetRef(critter, "_renderer", visual);
            SetRef(critter, "_bubble", CreateBubble(go.transform, new Vector2(0f, 1.2f)));
            Set(critter, "_lines", p =>
            {
                p.arraySize = lines.Length;
                for (int i = 0; i < lines.Length; i++) p.GetArrayElementAtIndex(i).stringValue = lines[i];
            });
        }

        // ================================================================== Competitive

        private static void BuildRunStats(string levelId, float parSeconds, int parPoofs)
        {
            var stats = new GameObject("RunStats").AddComponent<RunStats>();
            Set(stats, "_levelId", p => p.stringValue = levelId);
            Set(stats, "_parTime", p => p.floatValue = parSeconds);
            Set(stats, "_parPoofs", p => p.intValue = parPoofs);
        }

        private static void BuildRunHud(Transform canvas)
        {
            var go = new GameObject("RunHUD", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var hud = go.AddComponent<RunHUD>();
            // Soft dark card behind the timer so it reads on every sky colour.
            Panel(go.transform, "TimerCard", new Vector2(0f, 0.85f), new Vector2(0.15f, 1f), new Color(0.17f, 0.18f, 0.27f, 0.5f));
            TextMeshProUGUI timer = UIText(go.transform, "Timer", "0:00.00", 52f, TextAlignmentOptions.TopLeft, Color.white);
            timer.fontStyle = FontStyles.Bold;
            TextMeshProUGUI poofs = UIText(go.transform, "Poofs", "0 poofs", 30f, TextAlignmentOptions.TopLeft, Color.white);
            ((RectTransform)poofs.transform).offsetMax = new Vector2(-20f, -84f);
            TextMeshProUGUI split = UIText(go.transform, "Split", "", 36f, TextAlignmentOptions.Top, Ink);
            SetRef(hud, "_timer", timer);
            SetRef(hud, "_poofs", poofs);
            SetRef(hud, "_split", split);
        }

        // ================================================================== Sprites

        private static void MakePeopleSprites()
        {
            Vector2 c = new Vector2(0.5f, 0.5f), bottom = new Vector2(0.5f, 0f);
            _eyeOpen   = MakeTexSprite("eye_open", 4, 4, Small(new[] { "....", ".ee.", ".ee.", "...." }), c, false);
            _eyeClosed = MakeTexSprite("eye_closed", 4, 4, Small(new[] { "....", "....", "eeee", "...." }), c, false);
            _eyeHappy  = MakeTexSprite("eye_happy", 4, 4, Small(new[] { "....", ".ee.", "e..e", "...." }), c, false);
            _eyeWide   = MakeTexSprite("eye_wide", 4, 4, Small(new[] { ".ee.", "ewee", "eeee", ".ee." }), c, false);
            _eyeDizzy  = MakeTexSprite("eye_dizzy", 4, 4, Small(new[] { "e..e", ".ee.", ".ee.", "e..e" }), c, false);

            _bubbleBox = MakeTexSprite("bubble", 16, 16, FromArt(new[]
            {
                "...kkkkkkkkkk...", "..kwwwwwwwwwwk..", ".kwwwwwwwwwwwwk.", "kwwwwwwwwwwwwwwk",
                "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk",
                "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk", "kwwwwwwwwwwwwwwk",
                "kwwwwwwwwwwwwwwk", ".kwwwwwwwwwwwwk.", "..kwwwwwwwwwwk..", "...kkkkkkkkkk...",
            }, ('k', Ink), ('w', Hex("fffaf0"))), c, false, border: new Vector4(5f, 5f, 5f, 5f));

            _frog = MakeTexSprite("critter_frog", 16, 16, FromArt(new[]
            {
                "................", "................", "................", "................",
                "................", "...ww......ww...", "..wkkw....wkkw..", "..gggggggggggg..",
                ".gggggggggggggg.", ".gggpggggggpggg.", ".gggggkkkkggggg.", ".gggggggggggggg.",
                "..gllllllllllg..", "..gllllllllllg..", ".ggg.gg..gg.ggg.", "gg............gg",
            }, ('g', Hex("7fb069")), ('l', Hex("d8e8a8")), ('w', Color.white), ('k', Hex("2b2f45")), ('p', Hex("f4a6b8"))),
                bottom, false);

            _mole = MakeTexSprite("critter_mole", 16, 16, FromArt(new[]
            {
                "................", "................", "................", "................",
                "................", "......bbbb......", "....bbbbbbbb....", "...bbkbbbbkbb...",
                "...bbbbbbbbbb...", "..bbbbbppbbbbb..", "..bbbbbppbbbbb..", "..hhbbbbbbbbhh..",
                ".dddbbbbbbbbddd.", "dddddddddddddddd", "dddddddddddddddd", ".dddddddddddddd.",
            }, ('b', Hex("6e5a4e")), ('k', Hex("1e1a22")), ('p', Hex("f4a6b8")), ('h', Hex("e8b4a0")), ('d', Hex("8a6f5a"))),
                bottom, false);

            _salamander = MakeTexSprite("critter_salamander", 16, 16, FromArt(new[]
            {
                "................", "................", "................", "................",
                "................", "................", "................", "................",
                "..........ooo...", ".........okooo..", "oo.....oooooooo.", ".ooooooooooooo..",
                "..oyyyyyyyyoo...", "...oo.oo..oo....", "...o..o...o.....", "..oo.oo..oo.....",
            }, ('o', Hex("f08a3c")), ('y', Hex("ffd26a")), ('k', Hex("2b2f45"))), bottom, false);

            _bird = MakeTexSprite("critter_bird", 16, 16, FromArt(new[]
            {
                "................", "................", "................", "................",
                "................", "................", "......bbbb......", ".....bbbbbb.....",
                "....bbkbbbbyy...", "....bbbbbbbyy...", "...lbbbbbbbb....", "..llbbwwwwbb....",
                "...lbbwwwwbb....", "....bbbbbbb.....", ".....y...y......", "....yy..yy......",
            }, ('b', Hex("73b4ca")), ('l', Hex("4f8fa8")), ('w', Hex("eef3f8")), ('k', Hex("2b2f45")), ('y', Hex("f1d492"))),
                bottom, false);
        }

        /// <summary>4×4 eye art: e = eye colour, w = white highlight.</summary>
        private static Color32[] Small(string[] art)
        {
            var px = new Color32[16];
            for (int row = 0; row < 4; row++)
            for (int x = 0; x < 4; x++)
            {
                char ch = art[row][x];
                px[(3 - row) * 4 + x] = ch == 'e' ? (Color32)EyeColor : ch == 'w' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            }
            return px;
        }
    }
}

using System;
using System.Collections.Generic;
using Cloudfall.Elements;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// The little messages shown when Nim is sent back to a checkpoint.
    /// Default lines written by Ben (see Ben/GameJam26DeathMessage.txt).
    /// "CharName" or "{name}" in a line is replaced with <see cref="characterName"/>.
    ///
    /// Works without an asset (built-in defaults). To edit the lines:
    /// Assets > Create > Cloudfall > Defeat Messages, then assign it on the hazards / PlayerRespawn.
    /// </summary>
    [CreateAssetMenu(fileName = "DefeatMessages", menuName = "Cloudfall/Defeat Messages")]
    public class DefeatMessages : ScriptableObject
    {
        [Serializable]
        public class ElementalLines
        {
            [Tooltip("Nim's form when it happened.")]
            public ElementType form;
            [Tooltip("The element Nim touched.")]
            public ElementType cause;
            [TextArea] public string[] lines;
        }

        public string characterName = "Nim";

        public List<ElementalLines> elemental = new List<ElementalLines>
        {
            new ElementalLines
            {
                form = ElementType.Earth, cause = ElementType.Water, lines = new[]
                {
                    "CharName has turned to mud. Earth and Water don't mix!",
                    "CharName has melted into sludge. Earth and Water don't mix!",
                    "CharName has been washed away. Earth and Water don't mix!",
                },
            },
            new ElementalLines
            {
                form = ElementType.Water, cause = ElementType.Fire, lines = new[]
                {
                    "CharName has turned to steam. Water and Fire don't mix!",
                    "CharName has boiled away. Water and Fire don't mix!",
                    "CharName has been evaporated. Water and Fire don't mix!",
                },
            },
            new ElementalLines
            {
                form = ElementType.Fire, cause = ElementType.Air, lines = new[]
                {
                    "CharName has been blown away. Fire and Air don't mix!",
                    "CharName has been extinguished. Fire and Air don't mix!",
                    "CharName's spark has been put out. Fire and Air don't mix!",
                },
            },
            new ElementalLines
            {
                // Added in Ben's style for the team decision "Air is weak to Earth".
                form = ElementType.Air, cause = ElementType.Earth, lines = new[]
                {
                    "CharName has been grounded. Air and Earth don't mix!",
                    "CharName has been crushed flat. Air and Earth don't mix!",
                    "CharName has been buried in the dirt. Air and Earth don't mix!",
                },
            },
        };

        [TextArea]
        public string[] fall =
        {
            "CharName found a deep, dark hole. Watch your step!",
            "CharName forgot to jump. Watch your step!",
            "CharName succumbed to gravity. Watch your step!",
        };

        private static DefeatMessages _builtIn;

        /// <summary>Built-in defaults, used when no asset is assigned.</summary>
        public static DefeatMessages BuiltIn
        {
            get
            {
                if (_builtIn == null)
                {
                    _builtIn = CreateInstance<DefeatMessages>();
                    _builtIn.hideFlags = HideFlags.DontSave;
                }
                return _builtIn;
            }
        }

        public string PickFall() => Format(PickRandom(fall));

        public string PickElemental(ElementType form, ElementType cause)
        {
            foreach (ElementalLines set in elemental)
                if (set.form == form && set.cause == cause)
                    return Format(PickRandom(set.lines));
            return Format($"CharName and {cause} don't mix!");
        }

        private string Format(string line) =>
            string.IsNullOrEmpty(line) ? null : line.Replace("CharName", characterName).Replace("{name}", characterName);

        private static string PickRandom(string[] lines) =>
            lines == null || lines.Length == 0 ? null : lines[UnityEngine.Random.Range(0, lines.Length)];
    }
}

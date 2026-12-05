namespace Cloudfall.Elements
{
    /// <summary>
    /// Element forms and their weaknesses (from Ben's design notes).
    /// Nim's equipped power is its current FORM. Touching the element its form is weak to
    /// sends Nim back to the last checkpoint:
    ///   Earth form + Water = mud        ("Earth and Water don't mix!")
    ///   Water form + Fire  = steam      ("Water and Fire don't mix!")
    ///   Fire form  + Air   = blown out  ("Fire and Air don't mix!")
    ///   Air form   + Earth = grounded   ("Air and Earth don't mix!")  (team decision)
    /// The four weaknesses form a loop: Earth ← Water ← Fire ← Air ← Earth.
    /// </summary>
    public static class ElementRules
    {
        /// <summary>The element that defeats the given form (None = no weakness).</summary>
        public static ElementType WeaknessOf(ElementType form)
        {
            switch (form)
            {
                case ElementType.Earth: return ElementType.Water;
                case ElementType.Water: return ElementType.Fire;
                case ElementType.Fire:  return ElementType.Air;
                case ElementType.Air:   return ElementType.Earth;
                default:                return ElementType.None;
            }
        }

        /// <summary>True if a Nim in <paramref name="form"/> is defeated by touching <paramref name="element"/>.</summary>
        public static bool IsWeakTo(ElementType form, ElementType element) =>
            element != ElementType.None && WeaknessOf(form) == element;
    }
}

using Cloudfall.Elements;
using Cloudfall.Player;
using UnityEngine;

namespace Cloudfall.Core
{
    /// <summary>
    /// Sends Nim back to the last checkpoint, with one of Ben's messages.
    ///
    ///  • Fall:    pits / out-of-world. Always sends Nim back ("Watch your step!").
    ///  • Element: a water pool, fire, lava, wind gust... Only harms Nim if its current
    ///             FORM is weak to this element (see ElementRules), e.g. Earth form in water.
    ///             Tick "Harms All Forms" to make it dangerous to everyone.
    ///
    /// Works with trigger colliders (pits, water volumes) and solid ones (thorns, a lava Tilemap).
    /// Checked every physics step, so switching into a weak form while standing in it also counts.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        public enum HazardKind { Fall, Element }

        [SerializeField] private HazardKind _kind = HazardKind.Fall;
        [Tooltip("Element kind only: what this hazard is made of.")]
        [SerializeField] private ElementType _element = ElementType.Water;
        [Tooltip("Element kind only: also send back forms that are NOT weak to it (and formless Nim).")]
        [SerializeField] private bool _harmsAllForms;
        [Tooltip("Optional custom lines. Built-in defaults (Ben's) are used if empty.")]
        [SerializeField] private DefeatMessages _messages;

        public HazardKind Kind => _kind;
        public ElementType Element => _element;

        /// <summary>Would touching this defeat Nim in the given form? (Used by NimFace to look worried.)</summary>
        public bool Harms(ElementType form) =>
            _kind == HazardKind.Fall || _harmsAllForms || ElementRules.IsWeakTo(form, _element);

        private void OnTriggerEnter2D(Collider2D other) => Check(other);
        private void OnTriggerStay2D(Collider2D other) => Check(other);
        private void OnCollisionEnter2D(Collision2D collision) => Check(collision.collider);
        private void OnCollisionStay2D(Collision2D collision) => Check(collision.collider);

        private void Check(Collider2D other)
        {
            PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
            if (respawn == null || respawn.IsRespawning) return;

            DefeatMessages messages = _messages != null ? _messages : DefeatMessages.BuiltIn;

            if (_kind == HazardKind.Fall)
            {
                respawn.Respawn(messages.PickFall());
                return;
            }

            PlayerElements elements = respawn.GetComponent<PlayerElements>();
            ElementType form = elements != null && elements.Equipped != null
                ? elements.Equipped.Element
                : ElementType.None;

            if (ElementRules.IsWeakTo(form, _element))
                respawn.Respawn(messages.PickElemental(form, _element));
            else if (_harmsAllForms)
                respawn.Respawn(messages.PickFall());
        }
    }
}

using UnityEngine;

namespace Cloudfall.Elements
{
    /// <summary>
    /// Tints Nim's sprite to show its current element FORM, so the player always knows
    /// what they are weak to. Draw Nim's sprite in white/light grey so the tint reads well.
    /// Put on the player next to PlayerElements.
    /// </summary>
    [RequireComponent(typeof(PlayerElements))]
    public class PlayerFormVisuals : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private float _blendSpeed = 8f;

        [Header("Form colours (team palette)")]
        [SerializeField] private Color _noForm = Color.white;                           // plain cloud
        [SerializeField] private Color _water = new Color32(0x73, 0xb4, 0xca, 0xff);
        [SerializeField] private Color _earth = new Color32(0xa2, 0xb1, 0x8a, 0xff);
        [SerializeField] private Color _fire = new Color32(0xf0, 0x8a, 0x3c, 0xff);
        [SerializeField] private Color _air = new Color32(0xee, 0xf3, 0xf8, 0xff);

        private PlayerElements _elements;
        private Color _target;

        private void Awake()
        {
            _elements = GetComponent<PlayerElements>();
            if (_spriteRenderer == null) _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _target = _noForm;
        }

        private void OnEnable() => _elements.EquippedChanged += OnEquippedChanged;
        private void OnDisable() => _elements.EquippedChanged -= OnEquippedChanged;

        private void OnEquippedChanged(ElementPower power) =>
            _target = ColorFor(power != null ? power.Element : ElementType.None);

        private void Update()
        {
            if (_spriteRenderer == null) return;
            float t = 1f - Mathf.Exp(-_blendSpeed * Time.deltaTime);
            _spriteRenderer.color = Color.Lerp(_spriteRenderer.color, _target, t);
        }

        public Color ColorFor(ElementType element)
        {
            switch (element)
            {
                case ElementType.Water: return _water;
                case ElementType.Earth: return _earth;
                case ElementType.Fire:  return _fire;
                case ElementType.Air:   return _air;
                default:                return _noForm;
            }
        }
    }
}

using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Cloudfall.Player
{
    /// <summary>
    /// Reads keyboard + gamepad input every frame and exposes it as simple properties.
    /// Works with the new Input System (no .inputactions asset needed) and falls back
    /// to the legacy Input Manager if the project uses that instead.
    /// Runs before other scripts so "pressed this frame" values are fresh.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.6f)] private float _stickDeadzone = 0.25f;

        /// <summary>Horizontal input, -1 (left) .. +1 (right).</summary>
        public float MoveX { get; private set; }
        /// <summary>Vertical input, -1 (down) .. +1 (up).</summary>
        public float MoveY { get; private set; }
        /// <summary>True only on the frame jump was pressed.</summary>
        public bool JumpPressed { get; private set; }
        /// <summary>True while jump is held.</summary>
        public bool JumpHeld { get; private set; }
        /// <summary>True only on the frame "use power" was pressed.</summary>
        public bool PowerPressed { get; private set; }
        /// <summary>True while "use power" is held.</summary>
        public bool PowerHeld { get; private set; }
        /// <summary>-1 = previous power, +1 = next power, 0 = none (this frame).</summary>
        public int CyclePower { get; private set; }
        /// <summary>True only on the frame interact was pressed.</summary>
        public bool InteractPressed { get; private set; }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            Gamepad gp = Gamepad.current;

            float x = 0f, y = 0f;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            }
            if (gp != null)
            {
                Vector2 stick = gp.leftStick.ReadValue();
                if (Mathf.Abs(stick.x) > _stickDeadzone) x += stick.x;
                if (Mathf.Abs(stick.y) > _stickDeadzone) y += stick.y;
                Vector2 dpad = gp.dpad.ReadValue();
                x += dpad.x;
                y += dpad.y;
            }
            MoveX = Mathf.Clamp(x, -1f, 1f);
            MoveY = Mathf.Clamp(y, -1f, 1f);

            JumpPressed = (kb != null && kb.spaceKey.wasPressedThisFrame) || (gp != null && gp.buttonSouth.wasPressedThisFrame);
            JumpHeld    = (kb != null && kb.spaceKey.isPressed)           || (gp != null && gp.buttonSouth.isPressed);
            PowerPressed = (kb != null && kb.jKey.wasPressedThisFrame)    || (gp != null && gp.buttonWest.wasPressedThisFrame);
            PowerHeld    = (kb != null && kb.jKey.isPressed)              || (gp != null && gp.buttonWest.isPressed);
            InteractPressed = (kb != null && (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame))
                              || (gp != null && gp.buttonNorth.wasPressedThisFrame);

            int cycle = 0;
            if ((kb != null && kb.qKey.wasPressedThisFrame) || (gp != null && gp.leftShoulder.wasPressedThisFrame)) cycle -= 1;
            if ((kb != null && kb.eKey.wasPressedThisFrame) || (gp != null && gp.rightShoulder.wasPressedThisFrame)) cycle += 1;
            CyclePower = cycle;
#else
            MoveX = Mathf.Clamp(Input.GetAxisRaw("Horizontal"), -1f, 1f);
            MoveY = Mathf.Clamp(Input.GetAxisRaw("Vertical"), -1f, 1f);
            JumpPressed = Input.GetButtonDown("Jump");
            JumpHeld = Input.GetButton("Jump");
            PowerPressed = Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.JoystickButton2);
            PowerHeld = Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.JoystickButton2);
            InteractPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.JoystickButton3);
            int cycle = 0;
            if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.JoystickButton4)) cycle -= 1;
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.JoystickButton5)) cycle += 1;
            CyclePower = cycle;
#endif
        }
    }
}

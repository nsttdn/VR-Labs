using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Lab1
{
    /// <summary>
    /// Єдина точка зчитування клавіатури та миші.
    /// Якщо в Player Settings увімкнено стандартний Input Manager
    /// (Active Input Handling = "Input Manager (Old)" або "Both"),
    /// використовується клас UnityEngine.Input. Інакше — пакет Input System.
    /// </summary>
    public static class InputAdapter
    {
        /// <summary>Вектор руху WASD / стрілки: x — вліво/вправо, y — вперед/назад.</summary>
        public static Vector2 Move()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f)
                    - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f)
                    - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
#else
            return Vector2.zero;
#endif
        }

        /// <summary>Зміщення миші за кадр (у масштабі осей "Mouse X"/"Mouse Y").</summary>
        public static Vector2 Look()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#elif ENABLE_INPUT_SYSTEM
            var m = Mouse.current;
            return m == null ? Vector2.zero : m.delta.ReadValue() * 0.1f;
#else
            return Vector2.zero;
#endif
        }

        public static bool Jump()      => Down(KeyCode.Space);
        public static bool Sprint()    => Held(KeyCode.LeftShift);
        public static bool Interact()  => Down(KeyCode.E);
        public static bool Spawn()     => Down(KeyCode.F);
        public static bool ResetScene() => Down(KeyCode.R);
        public static bool Escape()    => Down(KeyCode.Escape);
        public static bool ToggleHelp() => Down(KeyCode.H);

        public static bool FireDown()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetMouseButtonDown(0);
#elif ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return false;
#endif
        }

        static bool Down(KeyCode code)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(code);
#elif ENABLE_INPUT_SYSTEM
            var key = Map(code);
            return Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
#else
            return false;
#endif
        }

        static bool Held(KeyCode code)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(code);
#elif ENABLE_INPUT_SYSTEM
            var key = Map(code);
            return Keyboard.current != null && Keyboard.current[key].isPressed;
#else
            return false;
#endif
        }

#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
        static Key Map(KeyCode code)
        {
            switch (code)
            {
                case KeyCode.Space:     return Key.Space;
                case KeyCode.LeftShift: return Key.LeftShift;
                case KeyCode.E:         return Key.E;
                case KeyCode.F:         return Key.F;
                case KeyCode.R:         return Key.R;
                case KeyCode.H:         return Key.H;
                case KeyCode.Escape:    return Key.Escape;
                default:                return Key.None;
            }
        }
#endif
    }
}

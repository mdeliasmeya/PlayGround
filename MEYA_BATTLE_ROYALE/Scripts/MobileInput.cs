using UnityEngine;

namespace MeyaBattleRoyale
{
    // Shared touch input state read by movement, camera and weapon scripts.
    public static class MobileInput
    {
        public static Vector2 Move;
        public static Vector2 Look;
        public static bool SprintHeld;
        public static bool FireHeld;
        public static bool JumpPressed;
        public static bool ReloadPressed;

        public static void ClearFrameInput()
        {
            Look = Vector2.zero;
            JumpPressed = false;
            ReloadPressed = false;
        }
    }
}

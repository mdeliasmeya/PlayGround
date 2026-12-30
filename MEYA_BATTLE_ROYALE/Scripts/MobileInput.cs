using UnityEngine;

namespace MeyaBattleRoyale
{
    public static class MobileInput
    {
        public static Vector2 Move;
        public static Vector2 Look;
        public static bool SprintHeld;
        public static bool FireHeld;
        private static bool jumpPressed;
        private static bool reloadPressed;

        public static void PressJump() => jumpPressed = true;
        public static void PressReload() => reloadPressed = true;

        public static bool ConsumeJump()
        {
            bool value = jumpPressed;
            jumpPressed = false;
            return value;
        }

        public static bool ConsumeReload()
        {
            bool value = reloadPressed;
            reloadPressed = false;
            return value;
        }

        public static void ClearLook() => Look = Vector2.zero;
    }
}

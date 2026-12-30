using UnityEngine;
using UnityEngine.EventSystems;

namespace MeyaBattleRoyale
{
    public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum ActionType { Fire, Sprint, Jump, Reload }
        [SerializeField] private ActionType actionType;

        public void OnPointerDown(PointerEventData eventData)
        {
            switch (actionType)
            {
                case ActionType.Fire: MobileInput.FireHeld = true; break;
                case ActionType.Sprint: MobileInput.SprintHeld = true; break;
                case ActionType.Jump: MobileInput.JumpPressed = true; break;
                case ActionType.Reload: MobileInput.ReloadPressed = true; break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (actionType == ActionType.Fire) MobileInput.FireHeld = false;
            if (actionType == ActionType.Sprint) MobileInput.SprintHeld = false;
        }

        private void OnDisable()
        {
            if (actionType == ActionType.Fire) MobileInput.FireHeld = false;
            if (actionType == ActionType.Sprint) MobileInput.SprintHeld = false;
        }
    }
}

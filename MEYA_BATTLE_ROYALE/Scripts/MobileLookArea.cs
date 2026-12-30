using UnityEngine;
using UnityEngine.EventSystems;

namespace MeyaBattleRoyale
{
    public class MobileLookArea : MonoBehaviour, IDragHandler
    {
        [SerializeField] private float sensitivity = 0.12f;

        public void OnDrag(PointerEventData eventData)
        {
            MobileInput.Look += eventData.delta * sensitivity;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace MeyaBattleRoyale
{
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.6f;

        private void Awake()
        {
            if (background == null) background = transform as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Vector2 half = background.rect.size * 0.5f;
            Vector2 normalized = new Vector2(
                half.x > 0 ? localPoint.x / half.x : 0,
                half.y > 0 ? localPoint.y / half.y : 0);
            normalized = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = new Vector2(normalized.x * half.x, normalized.y * half.y) * handleRange;
            MobileInput.Move = normalized;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            MobileInput.Move = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}

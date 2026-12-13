using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AegisProtocol.Core;

namespace AegisProtocol.UI
{
    /// <summary>Single-finger analog movement pad with full 360-degree direction.</summary>
    [DisallowMultipleComponent]
    public sealed class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField, Min(20f)] private float movementRadius = 64f;

        private RectTransform backgroundRect;
        private RectTransform knobRect;
        private PlayerInputReader inputReader;
        private int activePointerId = int.MinValue;

        public void Initialize(PlayerInputReader reader, RectTransform background, RectTransform knob, float radius)
        {
            inputReader = reader;
            backgroundRect = background;
            knobRect = knob;
            movementRadius = Mathf.Max(20f, radius);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                UpdateStick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            activePointerId = int.MinValue;
            if (inputReader != null)
                inputReader.SetMobileMoveVector(Vector2.zero);
            if (knobRect != null)
                knobRect.anchoredPosition = Vector2.zero;
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
            if (inputReader != null)
                inputReader.SetMobileMoveVector(Vector2.zero);
            if (knobRect != null)
                knobRect.anchoredPosition = Vector2.zero;
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (inputReader == null || backgroundRect == null || knobRect == null ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    backgroundRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return;
            }

            Vector2 clamped = Vector2.ClampMagnitude(localPoint, movementRadius);
            knobRect.anchoredPosition = clamped;
            inputReader.SetMobileMoveVector(clamped / movementRadius);
        }
    }
}

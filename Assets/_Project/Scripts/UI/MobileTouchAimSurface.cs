using UnityEngine;
using UnityEngine.EventSystems;
using AegisProtocol.Core;

namespace AegisProtocol.UI
{
    /// <summary>Turns right-side touch drags into the mech's world aim screen point.</summary>
    [DisallowMultipleComponent]
    public sealed class MobileTouchAimSurface : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private PlayerInputReader inputReader;
        private int activePointerId = int.MinValue;

        public void Initialize(PlayerInputReader reader) => inputReader = reader;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;
            SetAim(eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                SetAim(eventData.position);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                activePointerId = int.MinValue;
        }

        private void OnDisable() => activePointerId = int.MinValue;

        private void SetAim(Vector2 screenPosition)
        {
            if (inputReader != null)
                inputReader.SetMobileAimPosition(screenPosition);
        }
    }
}

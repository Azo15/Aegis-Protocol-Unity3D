using UnityEngine;
using UnityEngine.EventSystems;
using AegisProtocol.Core;

namespace AegisProtocol.UI
{
    /// <summary>Routes generated touch button presses and releases to the shared input reader.</summary>
    [DisallowMultipleComponent]
    public sealed class MobileTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileControlAction action;
        private PlayerInputReader inputReader;
        private int activePointerId = int.MinValue;

        public void Initialize(PlayerInputReader reader, MobileControlAction buttonAction)
        {
            inputReader = reader;
            action = buttonAction;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;
            inputReader?.SetMobileButtonState(action, true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            activePointerId = int.MinValue;
            inputReader?.SetMobileButtonState(action, false);
        }

        private void OnDisable()
        {
            if (activePointerId == int.MinValue)
                return;

            activePointerId = int.MinValue;
            inputReader?.SetMobileButtonState(action, false);
        }
    }
}

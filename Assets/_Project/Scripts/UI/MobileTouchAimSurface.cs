using UnityEngine;
using UnityEngine.EventSystems;
using AegisProtocol.Core;

namespace AegisProtocol.UI
{
    /// <summary>Turns right-side touch drags into the mech's world aim screen point.</summary>
    [DisallowMultipleComponent]
    public sealed class MobileTouchAimSurface : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private PlayerInputReader inputReader;

        public void Initialize(PlayerInputReader reader) => inputReader = reader;

        public void OnPointerDown(PointerEventData eventData) => SetAim(eventData.position);

        public void OnDrag(PointerEventData eventData) => SetAim(eventData.position);

        private void SetAim(Vector2 screenPosition)
        {
            if (inputReader != null)
                inputReader.SetMobileAimPosition(screenPosition);
        }
    }
}

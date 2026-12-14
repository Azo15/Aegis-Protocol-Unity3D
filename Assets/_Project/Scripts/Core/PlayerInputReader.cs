using UnityEngine;

namespace AegisProtocol.Core
{
    /// <summary>Immutable input values for one player update.</summary>
    public readonly struct PlayerInputSnapshot
    {
        public Vector2 MoveVector { get; }
        public Vector2 PointerScreenPosition { get; }
        public bool DashPressed { get; }
        public bool InteractPressed { get; }
        public bool PausePressed { get; }
        public bool PrimaryFirePressed { get; }
        public bool PrimaryFireHeld { get; }
        public bool PrimaryFireReleased { get; }
        public bool SecondaryFirePressed { get; }
        public bool SecondaryFireHeld { get; }
        public bool BuildSlot1Pressed { get; }
        public bool BuildSlot2Pressed { get; }
        public bool BuildSlot3Pressed { get; }
        public bool TacticalLightTogglePressed { get; }
        public bool MedkitPressed { get; }
        public bool CameraCyclePressed { get; }

        public PlayerInputSnapshot(
            Vector2 moveVector,
            Vector2 pointerScreenPosition,
            bool dashPressed = false,
            bool interactPressed = false,
            bool pausePressed = false,
            bool primaryFirePressed = false,
            bool primaryFireHeld = false,
            bool primaryFireReleased = false,
            bool secondaryFirePressed = false,
            bool secondaryFireHeld = false,
            bool buildSlot1Pressed = false,
            bool buildSlot2Pressed = false,
            bool buildSlot3Pressed = false,
            bool tacticalLightTogglePressed = false,
            bool medkitPressed = false,
            bool cameraCyclePressed = false)
        {
            MoveVector = Vector2.ClampMagnitude(moveVector, 1f);
            PointerScreenPosition = pointerScreenPosition;
            DashPressed = dashPressed;
            InteractPressed = interactPressed;
            PausePressed = pausePressed;
            PrimaryFirePressed = primaryFirePressed;
            PrimaryFireHeld = primaryFireHeld;
            PrimaryFireReleased = primaryFireReleased;
            SecondaryFirePressed = secondaryFirePressed;
            SecondaryFireHeld = secondaryFireHeld;
            BuildSlot1Pressed = buildSlot1Pressed;
            BuildSlot2Pressed = buildSlot2Pressed;
            BuildSlot3Pressed = buildSlot3Pressed;
            TacticalLightTogglePressed = tacticalLightTogglePressed;
            MedkitPressed = medkitPressed;
            CameraCyclePressed = cameraCyclePressed;
        }

        public static PlayerInputSnapshot Empty => new PlayerInputSnapshot(Vector2.zero, Vector2.zero);
    }

    /// <summary>Pluggable source for tests, replay, and automation input.</summary>
    public interface IPlayerInputSource
    {
        PlayerInputSnapshot ReadSnapshot();
    }

    /// <summary>Actions exposed by the runtime touch buttons.</summary>
    public enum MobileControlAction
    {
        PrimaryFire,
        SecondaryFire,
        Dash,
        Interact,
        BuildSlot1,
        BuildSlot2,
        BuildSlot3,
        Medkit,
        TacticalLight,
        CameraCycle,
        Pause
    }

    /// <summary>Reads classic Unity Input Manager values or accepts injected input.</summary>
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private IPlayerInputSource inputSource;
        private PlayerInputSnapshot simulatedSnapshot;
        private bool hasSimulatedSnapshot;
        private Vector2 mobileMoveVector;
        private Vector2 mobileAimPosition;
        private bool hasMobileAimPosition;
        private bool mobileAimInputEnabled;
        private bool mobilePrimaryHeld;
        private bool mobilePrimaryPressed;
        private bool mobilePrimaryReleased;
        private bool mobileSecondaryPressed;
        private bool mobileDashPressed;
        private bool mobileInteractPressed;
        private bool mobileBuild1Pressed;
        private bool mobileBuild2Pressed;
        private bool mobileBuild3Pressed;
        private bool mobileMedkitPressed;
        private bool mobileLightPressed;
        private bool mobileCameraPressed;
        private bool mobilePausePressed;

        public PlayerInputSnapshot CurrentSnapshot { get; private set; } = PlayerInputSnapshot.Empty;

        /// <summary>Updates the virtual stick. Values are normalized and diagonals are clamped.</summary>
        public void SetMobileMoveVector(Vector2 value) => mobileMoveVector = Vector2.ClampMagnitude(value, 1f);

        /// <summary>Sets the last touch aim point in screen pixels.</summary>
        public void SetMobileAimPosition(Vector2 screenPosition)
        {
            if (!mobileAimInputEnabled)
                return;

            mobileAimPosition = screenPosition;
            hasMobileAimPosition = true;
        }

        /// <summary>Locks mobile aiming to the dedicated aim surface, not other touch locations.</summary>
        public void SetMobileAimInputEnabled(bool enabled)
        {
            if (mobileAimInputEnabled == enabled)
                return;

            mobileAimInputEnabled = enabled;
            hasMobileAimPosition = enabled;
            if (enabled)
                mobileAimPosition = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        }

        /// <summary>Routes press/release actions from the generated touch controls.</summary>
        public void SetMobileButtonState(MobileControlAction action, bool pressed)
        {
            switch (action)
            {
                case MobileControlAction.PrimaryFire:
                    if (pressed && !mobilePrimaryHeld) mobilePrimaryPressed = true;
                    if (!pressed && mobilePrimaryHeld) mobilePrimaryReleased = true;
                    mobilePrimaryHeld = pressed;
                    break;
                case MobileControlAction.SecondaryFire: if (pressed) mobileSecondaryPressed = true; break;
                case MobileControlAction.Dash: if (pressed) mobileDashPressed = true; break;
                case MobileControlAction.Interact: if (pressed) mobileInteractPressed = true; break;
                case MobileControlAction.BuildSlot1: if (pressed) mobileBuild1Pressed = true; break;
                case MobileControlAction.BuildSlot2: if (pressed) mobileBuild2Pressed = true; break;
                case MobileControlAction.BuildSlot3: if (pressed) mobileBuild3Pressed = true; break;
                case MobileControlAction.Medkit: if (pressed) mobileMedkitPressed = true; break;
                case MobileControlAction.TacticalLight: if (pressed) mobileLightPressed = true; break;
                case MobileControlAction.CameraCycle: if (pressed) mobileCameraPressed = true; break;
                case MobileControlAction.Pause: if (pressed) mobilePausePressed = true; break;
            }
        }

        /// <summary>Releases held mobile inputs when the touch UI is hidden or disabled.</summary>
        public void ClearMobileInput()
        {
            mobileMoveVector = Vector2.zero;
            bool wasPrimaryHeld = mobilePrimaryHeld;
            mobilePrimaryHeld = false;
            mobilePrimaryReleased |= wasPrimaryHeld;
            hasMobileAimPosition = false;
            mobilePrimaryPressed = false;
            mobileSecondaryPressed = false;
            mobileDashPressed = false;
            mobileInteractPressed = false;
            mobileBuild1Pressed = false;
            mobileBuild2Pressed = false;
            mobileBuild3Pressed = false;
            mobileMedkitPressed = false;
            mobileLightPressed = false;
            mobileCameraPressed = false;
            mobilePausePressed = false;
        }

        /// <summary>Uses the supplied source instead of Unity's classic Input Manager.</summary>
        public void SetInputSource(IPlayerInputSource source)
        {
            inputSource = source;
            hasSimulatedSnapshot = false;
        }

        /// <summary>Supplies a deterministic snapshot; call each frame to simulate held input.</summary>
        public void SetSimulatedSnapshot(PlayerInputSnapshot snapshot)
        {
            simulatedSnapshot = snapshot;
            hasSimulatedSnapshot = true;
        }

        /// <summary>Returns to the injected source, if any, or the classic Input Manager.</summary>
        public void ClearSimulatedInput()
        {
            hasSimulatedSnapshot = false;
        }

        private void Update()
        {
            if (inputSource != null)
            {
                CurrentSnapshot = inputSource.ReadSnapshot();
                return;
            }

            if (hasSimulatedSnapshot)
            {
                CurrentSnapshot = simulatedSnapshot;
                return;
            }

            CurrentSnapshot = ReadClassicInput();
            ClearMobileEdges();
        }

        private PlayerInputSnapshot ReadClassicInput()
        {
            float moveX = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                moveX -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                moveX += 1f;

            float moveY = 0f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                moveY -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                moveY += 1f;

            Vector2 move = Vector2.ClampMagnitude(new Vector2(moveX, moveY) + mobileMoveVector, 1f);
            bool primaryHeld = Input.GetMouseButton(0) || mobilePrimaryHeld;

            return new PlayerInputSnapshot(
                move,
                mobileAimInputEnabled && hasMobileAimPosition
                    ? mobileAimPosition
                    : (Vector2)Input.mousePosition,
                dashPressed: Input.GetKeyDown(KeyCode.Space) || mobileDashPressed,
                interactPressed: Input.GetKeyDown(KeyCode.E) || mobileInteractPressed,
                pausePressed: Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || mobilePausePressed,
                primaryFirePressed: Input.GetMouseButtonDown(0) || mobilePrimaryPressed,
                primaryFireHeld: primaryHeld,
                primaryFireReleased: Input.GetMouseButtonUp(0) || mobilePrimaryReleased,
                secondaryFirePressed: Input.GetMouseButtonDown(1) || mobileSecondaryPressed,
                secondaryFireHeld: Input.GetMouseButton(1),
                buildSlot1Pressed: Input.GetKeyDown(KeyCode.Alpha1) || mobileBuild1Pressed,
                buildSlot2Pressed: Input.GetKeyDown(KeyCode.Alpha2) || mobileBuild2Pressed,
                buildSlot3Pressed: Input.GetKeyDown(KeyCode.Alpha3) || mobileBuild3Pressed,
                tacticalLightTogglePressed: Input.GetKeyDown(KeyCode.F) || mobileLightPressed,
                medkitPressed: Input.GetKeyDown(KeyCode.H) || mobileMedkitPressed,
                cameraCyclePressed: Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.V) || mobileCameraPressed);
        }

        private void ClearMobileEdges()
        {
            mobilePrimaryPressed = false;
            mobilePrimaryReleased = false;
            mobileSecondaryPressed = false;
            mobileDashPressed = false;
            mobileInteractPressed = false;
            mobileBuild1Pressed = false;
            mobileBuild2Pressed = false;
            mobileBuild3Pressed = false;
            mobileMedkitPressed = false;
            mobileLightPressed = false;
            mobileCameraPressed = false;
            mobilePausePressed = false;
        }
    }
}


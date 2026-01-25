using System;
using UnityEngine;

namespace Mario.Player {

public class PlayerInputHandler : MonoBehaviour
{
    public PlayerControls controls;

    public event Action<float> OnMove;

    public event Action OnSprintPressed;
    public event Action OnSprintReleased;

    public event Action OnCrouchPressed;
    public event Action OnCrouchReleased;

    public event Action OnJumpPressed;
    public event Action OnJumpReleased;
    // public event Action OnFire;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();

        controls.Gameplay.Move.performed += ctx => OnMove?.Invoke(ctx.ReadValue<float>());
        controls.Gameplay.Move.canceled += ctx => OnMove?.Invoke(0.0f);

        controls.Gameplay.Jump.performed += ctx => OnJumpPressed?.Invoke();
        controls.Gameplay.Jump.performed += ctx => OnJumpPressed?.Invoke();

        controls.Gameplay.Sprint.performed += ctx => OnSprintPressed?.Invoke();
        controls.Gameplay.Sprint.canceled += ctx => OnSprintReleased?.Invoke();

        controls.Gameplay.Crouch.performed += ctx => OnCrouchPressed?.Invoke();
        controls.Gameplay.Crouch.canceled += ctx => OnCrouchReleased?.Invoke();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }
}
}

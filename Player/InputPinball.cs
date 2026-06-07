using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class InputPinball : MonoBehaviour
{
    public static event Action<Vector2> OnMovementInput;
    public InputActionReference input_Go_Action;
    public InputActionReference input_Stop_Action;
    public MenuManager MenuManager;
    void FixedUpdate()
    {
        // 1. Capture des entr�es du joystick
        float H_Input = Input.GetAxis("Horizontal");
        float V_Input = Input.GetAxis("Vertical");

        Vector2 movementInput = new Vector2(H_Input, V_Input).normalized;

        if (movementInput.magnitude > GameConstante.DEAD_ZONE)
        {
            OnMovementInput?.Invoke(movementInput);
        }
        else
        {
            OnMovementInput?.Invoke(Vector2.zero);
        }
    }
    private void OnEnable()
    {
        input_Go_Action.action.performed += GoStarted;
        input_Stop_Action.action.performed += StopStarted;
    }
    private void OnDisable()
    {
        input_Go_Action.action.performed -= GoStarted;
        input_Stop_Action.action.performed -= StopStarted;
    }

    private void GoStarted(InputAction.CallbackContext context)
    {
        DebugSimple.LogDev("Go Started", DebugSimple.FLAG_INFO);
        MenuManager.HandleGoStarted();
    }

    private void StopStarted(InputAction.CallbackContext context)
    {
        DebugSimple.LogDev("Stop Started", DebugSimple.FLAG_INFO);

        MenuManager.HandleStopStarted();
    }

}

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput_Manager : MonoBehaviour
{
    private Player_Controls playerControls;

    private bool inputEnabled;
    private bool jumpInput;

    public Vector2 MovementInput
    {
        get
        {
            if (!inputEnabled ||
                playerControls == null)
            {
                return Vector2.zero;
            }

            return playerControls
                .PlayerMovement
                .Movement
                .ReadValue<Vector2>();
        }
    }

    public Vector2 WheelInput
    {
        get
        {
            if (!inputEnabled ||
                playerControls == null)
            {
                return Vector2.zero;
            }

            return playerControls
                .PlayerSelect
                .Wheel
                .ReadValue<Vector2>();
        }
    }

    public bool ShowWheelHeld
    {
        get
        {
            if (!inputEnabled ||
                playerControls == null)
            {
                return false;
            }

            float buttonValue =
                playerControls
                .PlayerSelect
                .ShowWheel
                .ReadValue<float>();

            return buttonValue > 0.5f;
        }
    }

    private void Awake()
    {
        playerControls =
            new Player_Controls();

        playerControls
            .PlayerMovement
            .Jump
            .performed += OnJumpInput;

        playerControls.Disable();
    }

    private void OnJumpInput(
        InputAction.CallbackContext context)
    {
        if (!inputEnabled)
        {
            return;
        }

        jumpInput = true;
    }

    public bool ConsumeJumpInput()
    {
        if (!inputEnabled)
        {
            return false;
        }

        bool jumpPressed = jumpInput;

        jumpInput = false;

        return jumpPressed;
    }

    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;

        if (playerControls == null)
        {
            return;
        }

        if (inputEnabled)
        {
            playerControls.Enable();
        }
        else
        {
            playerControls.Disable();
            ResetInputs();
        }
    }

    private void ResetInputs()
    {
        jumpInput = false;
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!inputEnabled ||
            playerControls == null)
        {
            return;
        }

        if (focus)
        {
            playerControls.Enable();
        }
        else
        {
            playerControls.Disable();
            ResetInputs();
        }
    }

    private void OnDisable()
    {
        if (playerControls != null)
        {
            playerControls.Disable();
        }

        ResetInputs();
    }

    private void OnDestroy()
    {
        if (playerControls == null)
        {
            return;
        }

        playerControls
            .PlayerMovement
            .Jump
            .performed -= OnJumpInput;

        playerControls.Dispose();
    }
}
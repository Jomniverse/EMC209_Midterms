using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(PlayerController_Manager))]
[RequireComponent(typeof(PlayerInput_Manager))]
[RequireComponent(typeof(PlayerColorWheel_Manager))]
public class PlayerNetwork_Manager : NetworkBehaviour
{
    private PlayerController_Manager playerController;
    private PlayerInput_Manager playerInput;
    private PlayerColorWheel_Manager playerColorWheel;

    private int playerIndex;

    private void Awake()
    {
        playerController =
            GetComponent<PlayerController_Manager>();

        playerInput =
            GetComponent<PlayerInput_Manager>();

        playerColorWheel =
            GetComponent<PlayerColorWheel_Manager>();
    }

    public override void OnNetworkSpawn()
    {
        playerInput.SetInputEnabled(
            IsLocalPlayer
        );

        playerIndex =
            (int)(OwnerClientId % 2);

        // Only the local copy creates and controls a wheel.
        playerColorWheel.SetColorWheelAccess(
            IsLocalPlayer,
            playerIndex
        );
    }

    private void Update()
    {
        if (!IsSpawned || !IsLocalPlayer)
        {
            return;
        }

        HandleColorWheel();
        HandleMovement();
    }

    private void HandleColorWheel()
    {
        playerColorWheel.HandleColorWheelInput(
            playerInput.ShowWheelHeld,
            playerInput.WheelInput
        );
    }

    private void HandleMovement()
    {
        Vector2 movementInput =
            playerController
            .GetCameraRelativeMovementInput(
                playerInput.MovementInput
            );

        bool jumpPressed =
            playerInput.ConsumeJumpInput();

        if (IsServer)
        {
            playerController.MovePlayer(
                movementInput,
                jumpPressed
            );
        }
        else
        {
            MovePlayerRpc(
                movementInput,
                jumpPressed
            );
        }
    }

    [Rpc(SendTo.Server)]
    private void MovePlayerRpc(
        Vector2 movementInput,
        bool jumpPressed)
    {
        playerController.MovePlayer(
            movementInput,
            jumpPressed
        );
    }

    public override void OnNetworkDespawn()
    {
        playerColorWheel.SetColorWheelAccess(
            false,
            playerIndex
        );

        playerInput.SetInputEnabled(false);
    }
}
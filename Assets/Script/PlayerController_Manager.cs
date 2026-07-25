using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController_Manager : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float walkingSpeed = 2f;
    [SerializeField] private float runningSpeed = 5f;
    [SerializeField] private float rotationSpeed = 15f;

    [Header("Jump And Gravity")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundedGravity = -2f;
    [SerializeField] private float jumpForce = 5f;

    private CharacterController characterController;
    private float verticalVelocity;

    public float verticalMovement;
    public float horizontalMovement;
    public float moveAmount;

    private void Awake()
    {
        characterController =
            GetComponent<CharacterController>();
    }

    public Vector2 GetCameraRelativeMovementInput(
        Vector2 rawMovementInput)
    {
        horizontalMovement = rawMovementInput.x;
        verticalMovement = rawMovementInput.y;

        moveAmount = Mathf.Clamp01(
            Mathf.Abs(horizontalMovement) +
            Mathf.Abs(verticalMovement)
        );

        if (moveAmount > 0f &&
            moveAmount <= 0.5f)
        {
            moveAmount = 0.5f;
        }
        else if (moveAmount > 0.5f)
        {
            moveAmount = 1f;
        }

        FindCamera();

        if (cameraTransform == null)
        {
            return rawMovementInput;
        }

        Vector3 cameraForward =
            cameraTransform.forward;

        Vector3 cameraRight =
            cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection =
            cameraForward * verticalMovement +
            cameraRight * horizontalMovement;

        moveDirection = Vector3.ClampMagnitude(
            moveDirection,
            1f
        );

        return new Vector2(
            moveDirection.x,
            moveDirection.z
        );
    }

    private void FindCamera()
    {
        if (cameraTransform != null)
        {
            return;
        }

        if (Camera.main != null)
        {
            cameraTransform =
                Camera.main.transform;
        }
    }

    public void MovePlayer(
        Vector2 movementInput,
        bool jumpPressed)
    {
        HandleJumpAndGravity(jumpPressed);

        Vector3 moveDirection =
            new Vector3(
                movementInput.x,
                0f,
                movementInput.y
            );

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        float inputAmount = Mathf.Clamp01(
            Mathf.Abs(movementInput.x) +
            Mathf.Abs(movementInput.y)
        );

        float currentSpeed;

        if (inputAmount > 0.5f)
        {
            currentSpeed = runningSpeed;
        }
        else
        {
            currentSpeed = walkingSpeed;
        }

        Vector3 horizontalMovement =
            moveDirection * currentSpeed;

        Vector3 verticalMovement =
            Vector3.up * verticalVelocity;

        Vector3 finalMovement =
            horizontalMovement + verticalMovement;

        characterController.Move(
            finalMovement * Time.deltaTime
        );

        HandleRotation(moveDirection);
    }

    private void HandleJumpAndGravity(
        bool jumpPressed)
    {
        if (characterController.isGrounded)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity =
                    groundedGravity;
            }

            if (jumpPressed)
            {
                verticalVelocity =
                    jumpForce;
            }
        }
        else
        {
            verticalVelocity +=
                gravity * Time.deltaTime;
        }
    }

    private void HandleRotation(
        Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion newRotation =
            Quaternion.LookRotation(
                moveDirection
            );

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                newRotation,
                rotationSpeed * Time.deltaTime
            );
    }
}
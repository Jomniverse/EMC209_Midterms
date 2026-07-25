using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WallTrigger_Manager : MonoBehaviour
{
    [Header("Wall")]
    [SerializeField] private Transform wallToMove;

    [Header("Wall Movement")]
    [SerializeField] private float moveDownDistance = 5f;
    [SerializeField] private float moveSpeed = 3f;

    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool triggerOnlyOnce = true;

    private Vector3 wallTargetPosition;

    private bool wallIsMoving;
    private bool hasBeenTriggered;

    private void Awake()
    {
        BoxCollider triggerCollider =
            GetComponent<BoxCollider>();

        triggerCollider.isTrigger = true;

        if (wallToMove != null)
        {
            wallTargetPosition =
                wallToMove.position +
                Vector3.down * moveDownDistance;
        }
    }

    private void Update()
    {
        if (!wallIsMoving)
        {
            return;
        }

        if (wallToMove == null)
        {
            return;
        }

        wallToMove.position =
            Vector3.MoveTowards(
                wallToMove.position,
                wallTargetPosition,
                moveSpeed * Time.deltaTime
            );

        if (Vector3.Distance(
                wallToMove.position,
                wallTargetPosition
            ) <= 0.001f)
        {
            wallToMove.position =
                wallTargetPosition;

            wallIsMoving = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        if (triggerOnlyOnce && hasBeenTriggered)
        {
            return;
        }

        if (wallToMove == null)
        {
            Debug.LogWarning(
                "Wall To Move is not assigned.",
                this
            );

            return;
        }

        hasBeenTriggered = true;
        wallIsMoving = true;
    }
}
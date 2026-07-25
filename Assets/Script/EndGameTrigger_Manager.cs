using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class EndGameTrigger_Manager : NetworkBehaviour
{
    [Header("End Game UI")]
    [SerializeField]
    private GameObject endGameCanvas;

    [Header("Trigger Settings")]
    [SerializeField]
    private bool triggerOnlyOnce = true;

    private BoxCollider triggerCollider;
    private Rigidbody triggerRigidbody;

    private bool hasBeenTriggered;

    private void Awake()
    {
        triggerCollider =
            GetComponent<BoxCollider>();

        triggerRigidbody =
            GetComponent<Rigidbody>();

        triggerCollider.isTrigger = true;

        triggerRigidbody.useGravity = false;
        triggerRigidbody.isKinematic = true;

        if (endGameCanvas != null)
        {
            endGameCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
  
        if (!IsSpawned || !IsServer)
        {
            return;
        }

        PlayerNetwork_Manager player =
            other.GetComponentInParent<PlayerNetwork_Manager>();

        if (player == null)
        {
            return;
        }

        if (triggerOnlyOnce && hasBeenTriggered)
        {
            return;
        }

        hasBeenTriggered = true;

        ShowEndGameCanvasRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void ShowEndGameCanvasRpc()
    {
        if (endGameCanvas == null)
        {
            Debug.LogWarning(
                "End Game Canvas is not assigned.",
                this
            );

            return;
        }

        endGameCanvas.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class GameStart_Manager : NetworkBehaviour
{
    [Header("Button")]
    [SerializeField] private GameObject buttonObject;

    [Header("Input")]
    [SerializeField] private KeyCode pressKey = KeyCode.E;

    [Header("Wall")]
    [SerializeField] private GameObject wallObject;
    [SerializeField] private float sinkTime = 2f;
    [SerializeField] private float sinkHeight = 5f;

    [Header("Timer")]
    [SerializeField] private float gameTime = 30f;
    [SerializeField] private TMP_Text timerText;

    private Collider buttonCollider;

    private bool hasInteracted = false;
    private bool timerIsRunning = false;

    private float currentTime;

    private void Start()
    {
        buttonCollider = buttonObject.GetComponent<Collider>();
        currentTime = gameTime;

        if (timerText != null)
        {
            timerText.text = "Time: " + currentTime.ToString("F0");
        }
    }

    private void Update()
    {
        CheckButtonPress();
        RunTimer();
    }

    private void CheckButtonPress()
    {
        if (hasInteracted)
        {
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            return;
        }

        if (buttonCollider.bounds.Contains(player.transform.position))
        {
            if (Input.GetKeyDown(pressKey))
            {
                StartGameServerRpc();
            }
        }
    }

    [ServerRpc]
    private void StartGameServerRpc()
    {
        StartGameClientRpc();
    }

    [ClientRpc]
    private void StartGameClientRpc()
    {
        if (hasInteracted)
        {
            return;
        }

        hasInteracted = true;
        timerIsRunning = true;

        Debug.Log("Game Started");

        StartCoroutine(SinkWall());
    }

    private void RunTimer()
    {
        if (!timerIsRunning)
        {
            return;
        }

        currentTime -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text = "Time: " + currentTime.ToString("F0");
        }

        if (currentTime <= 0)
        {
            timerIsRunning = false;
            currentTime = 0;

            if (timerText != null)
            {
                timerText.text = "Time: 0";
            }

            Coin_Manager.instance.GameOver();
        }
    }

    private IEnumerator SinkWall()
    {
        Vector3 startPosition = wallObject.transform.position;
        Vector3 targetPosition = startPosition + Vector3.down * sinkHeight;

        float elapsedTime = 0f;

        while (elapsedTime < sinkTime)
        {
            elapsedTime += Time.deltaTime;

            float timePercent = elapsedTime / sinkTime;

            wallObject.transform.position = Vector3.Lerp(startPosition, targetPosition, timePercent);

            yield return null;
        }

        wallObject.transform.position = targetPosition;
    }
}
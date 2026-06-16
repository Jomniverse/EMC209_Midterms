using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System.Collections.Generic;

public class CoinSpawner_Manager : NetworkBehaviour
{
    [Header("Coin")]
    [SerializeField] private NetworkObject coinPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private string spawnPointTag = "CoinSpawnPoint";
    [SerializeField] private int coinsToSpawn = 4;
    [SerializeField] private float spawnInterval = 5f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            return;
        }

        StartCoroutine(SpawnCoinsRoutine());
    }

    private IEnumerator SpawnCoinsRoutine()
    {
        while (true)
        {
            SpawnCoins();

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnCoins()
    {
        GameObject[] spawnPointObjects = GameObject.FindGameObjectsWithTag(spawnPointTag);

        if (spawnPointObjects.Length == 0)
        {
            Debug.Log("No Coin Spawn Points Detected");
            return;
        }

        List<GameObject> availableSpawnPoints = new List<GameObject>(spawnPointObjects);

        int spawnAmount = Mathf.Min(coinsToSpawn, availableSpawnPoints.Count);

        for (int i = 0; i < spawnAmount; i++)
        {
            int randomIndex = Random.Range(0, availableSpawnPoints.Count);

            Transform selectedSpawnPoint = availableSpawnPoints[randomIndex].transform;

            NetworkObject spawnedCoin = Instantiate(
                coinPrefab,
                selectedSpawnPoint.position,
                selectedSpawnPoint.rotation
            );

            spawnedCoin.Spawn(true);

            availableSpawnPoints.RemoveAt(randomIndex);
        }
    }
}
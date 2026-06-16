using System;
using Unity.Netcode;
using UnityEngine;

public class Coin : NetworkBehaviour, ICollectable
{
    public static event Action<int, int> OnCoinCollect;

    public int worth = 5;

    public void Collect(PlayerIndicator_Manager player)
    {
        if (player == null)
        {
            return;
        }

        CollectCoinServerRpc(player.PlayerIndex);
    }

    [ServerRpc]
    private void CollectCoinServerRpc(int playerIndex)
    {
        CollectCoinClientRpc(playerIndex, worth);

        NetworkObject.Despawn(true);
    }

    [ClientRpc]
    private void CollectCoinClientRpc(int playerIndex, int amount)
    {
        OnCoinCollect?.Invoke(playerIndex, amount);
    }
}
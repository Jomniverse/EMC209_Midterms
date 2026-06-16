using Unity.Netcode;
using UnityEngine;


public class PlayerIndicator_Manager : NetworkBehaviour
{
    [Header("Indicator Prefab")]
    [SerializeField] private Player_Number_Indicator playerNameIndicatorPrefab;

    [Header("Player Labels")]
    [SerializeField] private string[] playerNames = 
    { 
        "P1", 
        "P2", 
        "P3" 
    };

    [SerializeField]
    private Color[] playerTextColors =
    {
        Color.blue,
        Color.red,
        Color.green
    };

    private NetworkVariable<int> playerIndex = new NetworkVariable<int>();

    public int PlayerIndex
    {
        get
        {
            return playerIndex.Value;
        }
    }

    private Player_Number_Indicator currentIndicator;

    public override void OnNetworkSpawn()
    {
        CreateIndicator();

        playerIndex.OnValueChanged += HandlePlayerIndexChanged;

        if (IsServer && playerNames.Length > 0)
        {
            playerIndex.Value = (int)(OwnerClientId % (ulong)playerNames.Length);
        }

        ApplyIndicator(playerIndex.Value);
        ShowHUD(playerIndex.Value);
    }

    public override void OnNetworkDespawn()
    {
        playerIndex.OnValueChanged -= HandlePlayerIndexChanged;

        if (currentIndicator != null)
        {
            Destroy(currentIndicator.gameObject);
        }
    }

    private void HandlePlayerIndexChanged(int oldIndex, int newIndex)
    {
        ApplyIndicator(newIndex);
        ShowHUD(newIndex);
    }

    private void CreateIndicator()
    {
        if (playerNameIndicatorPrefab == null)
        {
            return;
        }

        if (currentIndicator != null)
        {
            return;
        }

        currentIndicator = Instantiate(playerNameIndicatorPrefab, transform);
    }

    private void ApplyIndicator(int index)
    {
        if (currentIndicator == null)
        {
            return;
        }

        if (playerNames.Length == 0)
        {
            return;
        }

        int safeIndex = index % playerNames.Length;

        string playerName = playerNames[safeIndex];

        Color textColor = Color.white;

        if (playerTextColors.Length > 0)
        {
            textColor = playerTextColors[safeIndex % playerTextColors.Length];
        }

        currentIndicator.PlayerIndicatorSetup(playerName, textColor);
    }

    private void ShowHUD(int index)
    {
        if (PlayerHUD_Manager.instance == null)
        {
            return;
        }

        PlayerHUD_Manager.instance.ShowPlayerUI(index);
    }
}
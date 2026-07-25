using Unity.Netcode;
using UnityEngine;

public class PlayerIndicator_Manager : NetworkBehaviour
{
    [Header("Indicator Prefab")]
    [SerializeField]
    private Player_Number_Indicator playerNameIndicatorPrefab;

    [Header("Mask Prefabs")]
    [SerializeField]
    private GameObject maskPrefabP1;

    [SerializeField]
    private GameObject maskPrefabP2;

    [Header("Player 1 Mask Materials")]
    [Tooltip(
        "Use the same order as the Player 1 HUD sprites."
    )]
    [SerializeField]
    private Material[] playerOneMaskMaterials;

    [Header("Player 2 Mask Materials")]
    [Tooltip(
        "Use the same order as the Player 2 HUD sprites."
    )]
    [SerializeField]
    private Material[] playerTwoMaskMaterials;

    [Header("Mask Placement")]
    [SerializeField]
    private Transform maskPlacement;

    [Header("Mask Material Slot")]
    [Tooltip(
        "The material slot on the mask renderer that changes color."
    )]
    [SerializeField]
    private int maskMaterialSlot = 0;

    [Header("Player Labels")]
    [SerializeField]
    private string[] playerNames =
    {
        "P1",
        "P2"
    };

    [SerializeField]
    private Color[] playerTextColors =
    {
        Color.blue,
        Color.red
    };

    private NetworkVariable<int> playerIndex =
        new NetworkVariable<int>();

    public int PlayerIndex
    {
        get
        {
            return playerIndex.Value;
        }
    }

    private Player_Number_Indicator currentIndicator;
    private GameObject currentMask;

    private int selectedMaskMaterialIndex;

    public override void OnNetworkSpawn()
    {
        selectedMaskMaterialIndex = 0;

        CreateIndicator();

        playerIndex.OnValueChanged +=
            HandlePlayerIndexChanged;

        if (IsServer && playerNames.Length > 0)
        {
            playerIndex.Value =
                (int)(
                    OwnerClientId %
                    (ulong)playerNames.Length
                );
        }

        ApplyIndicator(playerIndex.Value);
        ApplyMask(playerIndex.Value);
        ShowHUD(playerIndex.Value);
    }

    public override void OnNetworkDespawn()
    {
        playerIndex.OnValueChanged -=
            HandlePlayerIndexChanged;

        if (currentIndicator != null)
        {
            Destroy(currentIndicator.gameObject);
        }

        if (currentMask != null)
        {
            Destroy(currentMask);
        }
    }

    private void HandlePlayerIndexChanged(
        int oldIndex,
        int newIndex)
    {
        ApplyIndicator(newIndex);
        ApplyMask(newIndex);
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

        currentIndicator = Instantiate(
            playerNameIndicatorPrefab,
            transform
        );
    }

    private void ApplyIndicator(int index)
    {
        if (currentIndicator == null)
        {
            return;
        }

        if (playerNames == null ||
            playerNames.Length == 0)
        {
            return;
        }

        int safeIndex =
            index % playerNames.Length;

        string playerName =
            playerNames[safeIndex];

        Color textColor = Color.white;

        if (playerTextColors != null &&
            playerTextColors.Length > 0)
        {
            textColor =
                playerTextColors[
                    safeIndex %
                    playerTextColors.Length
                ];
        }

        currentIndicator.PlayerIndicatorSetup(
            playerName,
            textColor
        );
    }

    private void ApplyMask(int index)
    {
        if (maskPlacement == null)
        {
            return;
        }

        if (currentMask != null)
        {
            Destroy(currentMask);
            currentMask = null;
        }

        GameObject selectedMask = null;

        if (index == 0)
        {
            selectedMask = maskPrefabP1;
        }
        else if (index == 1)
        {
            selectedMask = maskPrefabP2;
        }

        if (selectedMask == null)
        {
            return;
        }

        currentMask = Instantiate(
            selectedMask,
            maskPlacement
        );

        currentMask.transform.localPosition =
            Vector3.zero;

        currentMask.transform.localRotation =
            Quaternion.identity;

        currentMask.transform.localScale =
            Vector3.one;

        ApplyCurrentMaskMaterial();
    }

    public void SetSelectedMaskIndex(
        int maskIndex)
    {
        selectedMaskMaterialIndex =
            Mathf.Max(0, maskIndex);

        ApplyCurrentMaskMaterial();
    }

    private void ApplyCurrentMaskMaterial()
    {
        if (currentMask == null)
        {
            return;
        }

        Material selectedMaterial =
            GetSelectedMaterial();

        if (selectedMaterial == null)
        {
            return;
        }

        Renderer[] maskRenderers =
            currentMask.GetComponentsInChildren<Renderer>(
                true
            );

        foreach (Renderer maskRenderer in maskRenderers)
        {
            if (maskRenderer == null)
            {
                continue;
            }

            Material[] materials =
                maskRenderer.sharedMaterials;

            if (materials == null ||
                materials.Length == 0)
            {
                continue;
            }

            if (maskMaterialSlot < 0 ||
                maskMaterialSlot >= materials.Length)
            {
                continue;
            }

            materials[maskMaterialSlot] =
                selectedMaterial;

            maskRenderer.sharedMaterials =
                materials;
        }
    }

    private Material GetSelectedMaterial()
    {
        Material[] selectedMaterials = null;

        if (playerIndex.Value == 0)
        {
            selectedMaterials =
                playerOneMaskMaterials;
        }
        else if (playerIndex.Value == 1)
        {
            selectedMaterials =
                playerTwoMaskMaterials;
        }

        if (selectedMaterials == null ||
            selectedMaterials.Length == 0)
        {
            return null;
        }

        if (selectedMaskMaterialIndex < 0 ||
            selectedMaskMaterialIndex >=
            selectedMaterials.Length)
        {
            return null;
        }

        return selectedMaterials[
            selectedMaskMaterialIndex
        ];
    }

    private void ShowHUD(int index)
    {
        if (PlayerHUD_Manager.instance == null)
        {
            return;
        }

        PlayerHUD_Manager.instance.ShowPlayerUI(
            index
        );
    }
}
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(PlayerIndicator_Manager))]
public class PlayerColorWheel_Manager : NetworkBehaviour
{
    [Header("Color Wheel Prefabs")]
    [SerializeField]
    private GameObject playerOneColorWheelPrefab;

    [SerializeField]
    private GameObject playerTwoColorWheelPrefab;

    [Header("Color Wheel Placement")]
    [Tooltip(
        "Optional. Leave empty to automatically find a Canvas."
    )]
    [SerializeField]
    private Transform colorWheelParent;

    [Header("Player 1 Mask Colors")]
    [Tooltip(
        "Must follow the same order as Player 1's HUD sprites and materials."
    )]
    [SerializeField]
    private MaskColor[] playerOneMaskColors =
    {
        MaskColor.Blue,
        MaskColor.Red,
        MaskColor.Yellow
    };

    [Header("Player 2 Mask Colors")]
    [Tooltip(
        "Must follow the same order as Player 2's HUD sprites and materials."
    )]
    [SerializeField]
    private MaskColor[] playerTwoMaskColors =
    {
        MaskColor.Purple,
        MaskColor.Orange,
        MaskColor.Green
    };

    private readonly NetworkVariable<int>
        selectedMaskIndex =
            new NetworkVariable<int>(
                0,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server
            );

    public static event System.Action MaskColorStateChanged;

    public int SelectedMaskIndex
    {
        get
        {
            return selectedMaskIndex.Value;
        }
    }

    public MaskColor CurrentMaskColor
    {
        get
        {
            return GetMaskColor(
                selectedMaskIndex.Value
            );
        }
    }

    private PlayerIndicator_Manager playerIndicator;

    private GameObject selectedColorWheelPrefab;
    private GameObject currentColorWheel;

    private MenuScript colorWheelMenu;

    private bool canUseColorWheel;
    private bool colorWheelOpen;

    private int assignedPlayerIndex;

    private void Awake()
    {
        playerIndicator =
            GetComponent<PlayerIndicator_Manager>();
    }

    public override void OnNetworkSpawn()
    {
        assignedPlayerIndex =
            (int)(OwnerClientId % 2);

        selectedMaskIndex.OnValueChanged +=
            HandleNetworkMaskChanged;

        ApplySelectedMask(
            selectedMaskIndex.Value
        );

        MaskColorStateChanged?.Invoke();
    }

    public override void OnNetworkDespawn()
    {
        selectedMaskIndex.OnValueChanged -=
            HandleNetworkMaskChanged;

        SetColorWheelVisible(false);
        DestroyColorWheel();

        MaskColorStateChanged?.Invoke();
    }

    public void SetColorWheelAccess(
        bool value,
        int playerIndex)
    {
        assignedPlayerIndex = playerIndex;
        canUseColorWheel = value;

        if (!canUseColorWheel)
        {
            SetColorWheelVisible(false);
            DestroyColorWheel();
            return;
        }

        SelectColorWheelPrefab();
        CreateColorWheel();
    }

    private void SelectColorWheelPrefab()
    {
        if (assignedPlayerIndex == 0)
        {
            selectedColorWheelPrefab =
                playerOneColorWheelPrefab;
        }
        else if (assignedPlayerIndex == 1)
        {
            selectedColorWheelPrefab =
                playerTwoColorWheelPrefab;
        }
        else
        {
            selectedColorWheelPrefab = null;
        }
    }

    public void HandleColorWheelInput(
        bool showWheel,
        Vector2 wheelInput)
    {
        if (!canUseColorWheel)
        {
            return;
        }

        if (showWheel && !colorWheelOpen)
        {
            SetColorWheelVisible(true);
        }
        else if (!showWheel && colorWheelOpen)
        {
            SetColorWheelVisible(false);
        }

        if (colorWheelOpen &&
            colorWheelMenu != null)
        {
            colorWheelMenu.SetWheelInput(
                wheelInput
            );
        }
    }

    private void CreateColorWheel()
    {
        if (currentColorWheel != null)
        {
            return;
        }

        if (selectedColorWheelPrefab == null)
        {
            Debug.LogWarning(
                "Color wheel prefab for Player " +
                (assignedPlayerIndex + 1) +
                " is not assigned.",
                this
            );

            return;
        }

        FindColorWheelParent();

        if (colorWheelParent == null)
        {
            Debug.LogWarning(
                "Color Wheel Parent was not found.",
                this
            );

            return;
        }

        currentColorWheel = Instantiate(
            selectedColorWheelPrefab,
            colorWheelParent,
            false
        );

        colorWheelMenu =
            currentColorWheel
            .GetComponentInChildren<MenuScript>(
                true
            );

        if (colorWheelMenu == null)
        {
            Debug.LogWarning(
                "MenuScript was not found inside " +
                "the selected Color Wheel prefab.",
                currentColorWheel
            );
        }
        else
        {
            colorWheelMenu.MaskSelected +=
                HandleLocalMaskSelected;

            colorWheelMenu.SetWheelEnabled(false);
        }

        currentColorWheel.SetActive(false);
        colorWheelOpen = false;
    }

    private void HandleLocalMaskSelected(
        int maskIndex)
    {
        if (!IsOwner)
        {
            return;
        }

        maskIndex = Mathf.Clamp(
            maskIndex,
            0,
            2
        );

        if (IsServer)
        {
            SetMaskOnServer(maskIndex);
        }
        else
        {
            SetMaskRpc(maskIndex);
        }
    }

    [Rpc(SendTo.Server)]
    private void SetMaskRpc(int maskIndex)
    {
        SetMaskOnServer(maskIndex);
    }

    private void SetMaskOnServer(int maskIndex)
    {
        if (!IsServer)
        {
            return;
        }

        selectedMaskIndex.Value =
            Mathf.Clamp(maskIndex, 0, 2);
    }

    private void HandleNetworkMaskChanged(
        int oldIndex,
        int newIndex)
    {
        ApplySelectedMask(newIndex);

        MaskColorStateChanged?.Invoke();
    }

    private void ApplySelectedMask(int maskIndex)
    {
        ApplyMaskToHUD(maskIndex);
        ApplyMaskToPlayerModel(maskIndex);
    }

    private void ApplyMaskToHUD(int maskIndex)
    {
        if (PlayerHUD_Manager.instance == null)
        {
            return;
        }

        PlayerHUD_Manager.instance.SetPlayerMask(
            assignedPlayerIndex,
            maskIndex
        );
    }

    private void ApplyMaskToPlayerModel(
        int maskIndex)
    {
        if (playerIndicator == null)
        {
            playerIndicator =
                GetComponent<PlayerIndicator_Manager>();
        }

        if (playerIndicator == null)
        {
            return;
        }

        playerIndicator.SetSelectedMaskIndex(
            maskIndex
        );
    }

    private MaskColor GetMaskColor(int maskIndex)
    {
        MaskColor[] selectedColors = null;

        if (assignedPlayerIndex == 0)
        {
            selectedColors =
                playerOneMaskColors;
        }
        else if (assignedPlayerIndex == 1)
        {
            selectedColors =
                playerTwoMaskColors;
        }

        if (selectedColors == null ||
            selectedColors.Length == 0)
        {
            return MaskColor.None;
        }

        if (maskIndex < 0 ||
            maskIndex >= selectedColors.Length)
        {
            return MaskColor.None;
        }

        return selectedColors[maskIndex];
    }

    private void FindColorWheelParent()
    {
        if (colorWheelParent != null)
        {
            return;
        }

        Canvas canvas =
            FindFirstObjectByType<Canvas>();

        if (canvas != null)
        {
            colorWheelParent =
                canvas.transform;
        }
    }

    private void SetColorWheelVisible(
        bool visible)
    {
        if (visible)
        {
            if (!canUseColorWheel)
            {
                return;
            }

            if (currentColorWheel == null)
            {
                CreateColorWheel();
            }

            if (currentColorWheel == null)
            {
                return;
            }

            currentColorWheel.SetActive(true);
            colorWheelOpen = true;

            if (colorWheelMenu != null)
            {
                colorWheelMenu.SetWheelEnabled(true);
            }
        }
        else
        {
            colorWheelOpen = false;

            if (colorWheelMenu != null)
            {
                colorWheelMenu.SetWheelEnabled(false);
            }

            if (currentColorWheel != null)
            {
                currentColorWheel.SetActive(false);
            }
        }
    }

    private void DestroyColorWheel()
    {
        colorWheelOpen = false;

        if (colorWheelMenu != null)
        {
            colorWheelMenu.MaskSelected -=
                HandleLocalMaskSelected;
        }

        if (currentColorWheel != null)
        {
            Destroy(currentColorWheel);
        }

        currentColorWheel = null;
        colorWheelMenu = null;
    }

    private void OnDisable()
    {
        SetColorWheelVisible(false);
    }

    private void OnDestroy()
    {
        DestroyColorWheel();
    }
}
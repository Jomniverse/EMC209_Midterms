using UnityEngine;

public class ColorPlatform_Manager : MonoBehaviour
{
    [Header("Required Player Color")]
    [SerializeField]
    private MaskColor platformColor = MaskColor.Red;

    [Header("Platform Colliders")]
    [Tooltip(
        "Leave empty to automatically find all Colliders " +
        "on this object and its children."
    )]
    [SerializeField]
    private Collider[] platformColliders;

    [Header("Platform Renderers")]
    [Tooltip(
        "Leave empty to automatically find all Renderers " +
        "on this object and its children."
    )]
    [SerializeField]
    private Renderer[] platformRenderers;

    [Header("Platform Materials")]
    [SerializeField]
    private Material solidMaterial;

    [SerializeField]
    private Material transparentMaterial;

    private bool platformIsSolid;
    private bool platformStateInitialized;

    private void Awake()
    {
        FindPlatformComponents();
    }

    private void OnEnable()
    {
        PlayerColorWheel_Manager.MaskColorStateChanged +=
            RefreshPlatformState;
    }

    private void Start()
    {
        RefreshPlatformState();
    }

    private void OnDisable()
    {
        PlayerColorWheel_Manager.MaskColorStateChanged -=
            RefreshPlatformState;
    }

    private void FindPlatformComponents()
    {
        if (!HasValidCollider())
        {
            platformColliders =
                GetComponentsInChildren<Collider>(true);
        }

        if (!HasValidRenderer())
        {
            platformRenderers =
                GetComponentsInChildren<Renderer>(true);
        }
    }

    private bool HasValidCollider()
    {
        if (platformColliders == null ||
            platformColliders.Length == 0)
        {
            return false;
        }

        foreach (Collider platformCollider in platformColliders)
        {
            if (platformCollider != null)
            {
                return true;
            }
        }

        return false;
    }

    private bool HasValidRenderer()
    {
        if (platformRenderers == null ||
            platformRenderers.Length == 0)
        {
            return false;
        }

        foreach (Renderer platformRenderer in platformRenderers)
        {
            if (platformRenderer != null)
            {
                return true;
            }
        }

        return false;
    }

    private void RefreshPlatformState()
    {
        PlayerColorWheel_Manager[] players =
            FindObjectsByType<PlayerColorWheel_Manager>(
                FindObjectsSortMode.None
            );

        bool playerHasRequiredColor = false;

        foreach (PlayerColorWheel_Manager player in players)
        {
            if (player == null)
            {
                continue;
            }

            if (!player.IsSpawned)
            {
                continue;
            }

            if (player.CurrentMaskColor == platformColor)
            {
                playerHasRequiredColor = true;
                break;
            }
        }

        SetPlatformSolid(playerHasRequiredColor);
    }

    private void SetPlatformSolid(bool isSolid)
    {
        if (platformStateInitialized &&
            platformIsSolid == isSolid)
        {
            return;
        }

        platformStateInitialized = true;
        platformIsSolid = isSolid;

        SetCollidersEnabled(isSolid);
        SetPlatformMaterial(isSolid);
    }

    private void SetCollidersEnabled(bool isEnabled)
    {
        if (platformColliders == null)
        {
            return;
        }

        foreach (Collider platformCollider in platformColliders)
        {
            if (platformCollider == null)
            {
                continue;
            }

            platformCollider.enabled = isEnabled;
        }
    }

    private void SetPlatformMaterial(bool isSolid)
    {
        if (platformRenderers == null)
        {
            return;
        }

        Material selectedMaterial;

        if (isSolid)
        {
            selectedMaterial = solidMaterial;
        }
        else
        {
            selectedMaterial = transparentMaterial;
        }

        if (selectedMaterial == null)
        {
            Debug.LogWarning(
                "A platform material is not assigned.",
                this
            );

            return;
        }

        foreach (Renderer platformRenderer in platformRenderers)
        {
            if (platformRenderer == null)
            {
                continue;
            }

            platformRenderer.sharedMaterial =
                selectedMaterial;
        }
    }
}
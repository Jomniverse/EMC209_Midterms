using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD_Manager : MonoBehaviour
{
    public static PlayerHUD_Manager instance;

    [Header("Player 1 Mask Image")]
    [SerializeField]
    private Image p1MaskImage;

    [Header("Player 1 Mask Sprites")]
    [SerializeField]
    private Sprite[] p1MaskSprites;

    [Header("Player 2 Mask Image")]
    [SerializeField]
    private Image p2MaskImage;

    [Header("Player 2 Mask Sprites")]
    [SerializeField]
    private Sprite[] p2MaskSprites;

    private int currentP1MaskIndex;
    private int currentP2MaskIndex;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        currentP1MaskIndex = 0;
        currentP2MaskIndex = 0;

        if (p1MaskImage != null)
        {
            p1MaskImage.gameObject.SetActive(false);
        }

        if (p2MaskImage != null)
        {
            p2MaskImage.gameObject.SetActive(false);
        }
    }

    public void ShowPlayerUI(int playerIndex)
    {
        if (playerIndex == 0)
        {
            ShowPlayerOneUI();
        }
        else if (playerIndex == 1)
        {
            ShowPlayerTwoUI();
        }
    }

    private void ShowPlayerOneUI()
    {
        if (p1MaskImage == null)
        {
            return;
        }

        p1MaskImage.gameObject.SetActive(true);

        SetPlayerMask(
            0,
            currentP1MaskIndex
        );
    }

    private void ShowPlayerTwoUI()
    {
        if (p2MaskImage == null)
        {
            return;
        }

        p2MaskImage.gameObject.SetActive(true);

        SetPlayerMask(
            1,
            currentP2MaskIndex
        );
    }

    public void SetPlayerMask(
        int playerIndex,
        int maskIndex)
    {
        if (playerIndex == 0)
        {
            SetPlayerOneMask(maskIndex);
        }
        else if (playerIndex == 1)
        {
            SetPlayerTwoMask(maskIndex);
        }
    }

    private void SetPlayerOneMask(int maskIndex)
    {
        if (p1MaskImage == null)
        {
            return;
        }

        if (p1MaskSprites == null ||
            p1MaskSprites.Length == 0)
        {
            return;
        }

        if (maskIndex < 0 ||
            maskIndex >= p1MaskSprites.Length)
        {
            return;
        }

        Sprite selectedSprite =
            p1MaskSprites[maskIndex];

        if (selectedSprite == null)
        {
            return;
        }

        currentP1MaskIndex = maskIndex;

        p1MaskImage.sprite = selectedSprite;
        p1MaskImage.gameObject.SetActive(true);
    }

    private void SetPlayerTwoMask(int maskIndex)
    {
        if (p2MaskImage == null)
        {
            return;
        }

        if (p2MaskSprites == null ||
            p2MaskSprites.Length == 0)
        {
            return;
        }

        if (maskIndex < 0 ||
            maskIndex >= p2MaskSprites.Length)
        {
            return;
        }

        Sprite selectedSprite =
            p2MaskSprites[maskIndex];

        if (selectedSprite == null)
        {
            return;
        }

        currentP2MaskIndex = maskIndex;

        p2MaskImage.sprite = selectedSprite;
        p2MaskImage.gameObject.SetActive(true);
    }

    public int GetCurrentMaskIndex(int playerIndex)
    {
        if (playerIndex == 0)
        {
            return currentP1MaskIndex;
        }

        if (playerIndex == 1)
        {
            return currentP2MaskIndex;
        }

        return 0;
    }
}
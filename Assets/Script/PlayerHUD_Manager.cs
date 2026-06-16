using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD_Manager : MonoBehaviour
{
    public static PlayerHUD_Manager instance;

    [Header("Player UI Texts")]
    public TextMeshProUGUI p1Text;
    public TextMeshProUGUI p2Text;

    [Header("Player Progress Sliders")]
    public Slider p1ProgressSlider;
    public Slider p2ProgressSlider;

    [Header("Result Text")]
    public TextMeshProUGUI resultText;

    private void Awake()
    {
        instance = this;

        p1Text.gameObject.SetActive(false);
        p2Text.gameObject.SetActive(false);

        p1ProgressSlider.gameObject.SetActive(false);
        p2ProgressSlider.gameObject.SetActive(false);

        p1ProgressSlider.maxValue = 50;
        p2ProgressSlider.maxValue = 50;

        p1ProgressSlider.value = 0;
        p2ProgressSlider.value = 0;

        if (resultText != null)
        {
            resultText.text = "";
        }
    }

    public void ShowPlayerUI(int playerIndex)
    {
        if (playerIndex == 0)
        {
            p1Text.gameObject.SetActive(true);
            p1ProgressSlider.gameObject.SetActive(true);

            p1Text.text = "P1";
            p1Text.color = Color.blue;
        }
        else if (playerIndex == 1)
        {
            p2Text.gameObject.SetActive(true);
            p2ProgressSlider.gameObject.SetActive(true);

            p2Text.text = "P2";
            p2Text.color = Color.red;
        }
    }

    public void UpdateProgressBar(int playerIndex, int progressAmount)
    {
        if (playerIndex == 0)
        {
            p1ProgressSlider.value = progressAmount;
        }
        else if (playerIndex == 1)
        {
            p2ProgressSlider.value = progressAmount;
        }
    }

    public void ShowWinner(int winnerIndex)
    {
        if (resultText == null)
        {
            return;
        }

        int localPlayerIndex = (int)(NetworkManager.Singleton.LocalClientId % 2);

        if (localPlayerIndex == winnerIndex)
        {
            resultText.text = "You win";
        }
        else
        {
            resultText.text = "You lose";
        }
    }

    public void ShowBothLose()
    {
        if (resultText == null)
        {
            return;
        }

        resultText.text = "You lose";
    }
}
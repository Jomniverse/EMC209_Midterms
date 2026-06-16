using TMPro;
using UnityEngine;

public class Coin_Manager : MonoBehaviour
{
    public static Coin_Manager instance;

    [Header("Score Settings")]
    [SerializeField] private int maxScore = 50;

    private int p1ProgressAmount;
    private int p2ProgressAmount;

    private bool gameEnded = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        p1ProgressAmount = 0;
        p2ProgressAmount = 0;

        Coin.OnCoinCollect += IncreaseProgressAmount;
    }

    private void OnDestroy()
    {
        Coin.OnCoinCollect -= IncreaseProgressAmount;
    }

    private void IncreaseProgressAmount(int playerIndex, int amount)
    {
        if (gameEnded)
        {
            return;
        }

        if (playerIndex == 0)
        {
            p1ProgressAmount += amount;

            PlayerHUD_Manager.instance.UpdateProgressBar(playerIndex, p1ProgressAmount);

            if (p1ProgressAmount >= maxScore)
            {
                GameWinner(0);
            }
        }
        else if (playerIndex == 1)
        {
            p2ProgressAmount += amount;

            PlayerHUD_Manager.instance.UpdateProgressBar(playerIndex, p2ProgressAmount);

            if (p2ProgressAmount >= maxScore)
            {
                GameWinner(1);
            }
        }
    }

    public void GameOver()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;

        PlayerHUD_Manager.instance.ShowBothLose();

        Debug.Log("Timer ended. Both players lose.");
    }

    private void GameWinner(int winnerIndex)
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;

        PlayerHUD_Manager.instance.ShowWinner(winnerIndex);

        if (winnerIndex == 0)
        {
            Debug.Log("P1 wins. P2 loses.");
        }
        else if (winnerIndex == 1)
        {
            Debug.Log("P2 wins. P1 loses.");
        }
    }
}
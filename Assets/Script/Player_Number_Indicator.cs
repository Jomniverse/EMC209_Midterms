using TMPro;
using UnityEngine;

public class Player_Number_Indicator : MonoBehaviour
{
    public Vector3 Offset = new Vector3(0, 2, 0);

    public TextMeshPro playerText;

    private void Start()
    {
        transform.localPosition = Offset;
    }

    private void LateUpdate()
    {
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }

    public void PlayerIndicatorSetup(string playerName, Color textColor)
    {
        if (playerText == null)
        {
            return;
        }

        playerText.text = playerName;
        playerText.color = textColor;
    }
}
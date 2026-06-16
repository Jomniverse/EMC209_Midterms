using UnityEngine;

public class PlayerCollector_Manager : MonoBehaviour
{
    private PlayerIndicator_Manager playerIndicator;

    private void Awake()
    {
        playerIndicator = GetComponent<PlayerIndicator_Manager>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        ICollectable coin = collision.GetComponent<ICollectable>();

        if (coin != null)
        {
            coin.Collect(playerIndicator);
        }
    }
}
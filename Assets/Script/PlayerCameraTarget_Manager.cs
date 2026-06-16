using Unity.Netcode;
using UnityEngine;

public class PlayerCameraTarget_Manager : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
            return;

        Camera_Manager cameraFollow = Camera.main.GetComponent<Camera_Manager>();

        if (cameraFollow != null)
            cameraFollow.SetTarget(transform);
    }

}

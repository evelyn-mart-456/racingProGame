using UnityEngine;
using Unity.Netcode;

public class AssignCameraTarget : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Camera.main.GetComponent<FollowCar>().target = transform;
        }
    }
}


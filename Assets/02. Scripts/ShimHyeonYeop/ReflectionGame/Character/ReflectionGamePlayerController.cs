using UnityEngine;

public class ReflectionGamePlayerController : PlayerController
{
    private Rigidbody rb;

    CrossCamera crossCamera;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsOwner)
        {
            crossCamera = Camera.main.gameObject.GetComponent<CrossCamera>();
            crossCamera.SetCamera(transform);
        }
    }

}

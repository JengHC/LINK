using UnityEngine;

public class CrossCamera : MonoBehaviour
{
    Transform playerTransform;
    Vector3 Offset;

    void LateUpdate()
    {
        if (playerTransform == null)
        {
            return;
        }
        transform.position = playerTransform.position + Offset;
    }

    public void SetCamera(Transform playerTransform)
    {
        this.playerTransform = playerTransform;
        Offset = transform.position - playerTransform.position;
    }
}

using UnityEngine;

public class DungCamera : MonoBehaviour
{
    Transform playerTransform;
    Vector3 Offset;

    void Start()
    {
        playerTransform = DungPlayer.instance.transform;
        Offset = transform.position - playerTransform.position;
    }

    void LateUpdate()
    {
        transform.position = playerTransform.position + Offset;
    }
}

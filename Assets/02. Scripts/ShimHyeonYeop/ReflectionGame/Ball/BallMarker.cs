using UnityEngine;

public class BallMarker : MonoBehaviour
{
    public Transform ball;   // 공의 Transform
    public float groundY = 0.1f; // 바닥 높이 (필요하면 Terrain 높이에 맞춰 변경 가능)

    Transform markerTransform;

    private void Start()
    {
        markerTransform = transform;
    }

    public void SetBall(Transform ballTransfrom)
    {
        ball = ballTransfrom;
    }

    void Update()
    {
        if (ball == null)
        {
            return;
        }
        // 공의 x, z 좌표를 따라가고, y 좌표는 groundY로 설정
        markerTransform.position = new Vector3(ball.position.x, groundY, ball.position.z);
    }
}

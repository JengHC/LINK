using UnityEngine;

public class ShotCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;         // 추적할 대상
    [SerializeField] private Vector3 offset = new Vector3(10f, 15f, -10f); // 탑뷰 대각선 오프셋
    [SerializeField] private float smoothSpeed = 0.125f;

    private void LateUpdate()
    {
        if (target == null) return;

        // 목표 위치 계산
        Vector3 desiredPosition = target.position + offset;
        // 부드럽게 Lerp로 이동
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // 타겟을 바라보게(필요 시)
        transform.LookAt(target);
    }

    /// <summary>
    /// 추적 대상을 변경하는 메서드
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}

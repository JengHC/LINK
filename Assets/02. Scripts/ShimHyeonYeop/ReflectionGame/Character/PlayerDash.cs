using UnityEngine;
using System.Collections;

public class PlayerDash : MonoBehaviour
{
    public float maxDashDistance = 5f; // 최대 대시 거리
    public float dashSpeed = 50f;  // 대시 속도
    public float dashDuration = 0.15f; // 대시 지속 시간
    public float dashCooldown = 1f;  // 대시 쿨타임

    private bool canDash = true;
    private Vector3 dashTarget;
    private Rigidbody rb;
    private bool isDashing = false;
    private ReflectionGamePlayerController playerController; // 이동 스크립트 참조

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerController = GetComponent<ReflectionGamePlayerController>(); // PlayerController2 참조 가져오기
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        // 마우스 방향으로 대시 목표 위치 설정
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000, LayerMask.GetMask("Ground")))
        {
            Vector3 targetPosition = hit.point;
            Vector3 direction = (targetPosition - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

            // 목표 지점이 최대 대시 거리보다 크다면, 최대 대시 거리까지 설정
            if (distanceToTarget > maxDashDistance)
            {
                dashTarget = transform.position + direction * maxDashDistance;
            }
            else
            {
                dashTarget = targetPosition;
            }
        }
        else
        {
            // 마우스 위치가 유효하지 않으면 정면으로 최대 대시 거리만큼 이동
            dashTarget = transform.position + transform.forward * maxDashDistance;
        }

        float elapsedTime = 0f;

        while (elapsedTime < dashDuration)
        {
            Vector3 direction = (dashTarget - transform.position).normalized;
            rb.linearVelocity = direction * dashSpeed;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(dashCooldown);
    }

    // 외부에서 대시 상태 확인 가능하도록 public 함수 추가
    public bool IsDashing()
    {
        return isDashing;
    }
}

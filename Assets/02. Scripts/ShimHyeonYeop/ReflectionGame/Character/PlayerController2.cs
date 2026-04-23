using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    Vector3 targetPosition;
    [SerializeField] float moveSpeed = 5;
    private Rigidbody rb;
    private PlayerDash playerDash;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerDash = GetComponent<PlayerDash>();
        targetPosition = transform.position; // 초기 위치 설정
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1) && !playerDash.IsDashing()) // 대시 중이 아닐 때만 목표 갱신
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000, LayerMask.GetMask("Ground")))
            {
                targetPosition = hit.point;
            }
        }
    }

    private void FixedUpdate()
    {
        if (playerDash.IsDashing()) return; // 대시 중이면 이동하지 않음

        Vector3 direction = targetPosition - transform.position;
        if (direction.magnitude > moveSpeed * Time.fixedDeltaTime)
        {
            Vector3 movementVector = direction.normalized * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(transform.position + movementVector);
        }
    }

    // 대시 후 호출될 함수
    public void UpdateTargetPositionAfterDash()
    {
        targetPosition = transform.position; // 대시 후 현재 위치를 새로운 목표로 설정
    }
}

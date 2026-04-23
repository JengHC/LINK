using System.Collections;
using UnityEngine;

public class ShotPlayerController : MonoBehaviour
{
    [Header("발사 설정")]
    public float forceMultiplier = 70f;        // 발사 시 적용할 임펄스 힘
    public float maxDragDistance = 1f;           // 최대 드래그 거리 (조준 제한)

    [Header("Prefab 초기 위치 설정 (선택 사항)")]
    public Vector3 initialPosition;            // 인스펙터에서 초기 위치 지정 가능

    [Header("벽 튕김 보정")]
    public float bounceMultiplier = 2f;         // 벽에 부딪힌 후 속도에 곱해질 값

    private float lineLength = 4f;               // 조준선 길이

    // 내부 변수들
    private int bounceCount = 0;                // 벽에 튕긴 횟수
    private bool shotCompleted = false;         // 발사가 완료되었는지 여부
    private bool checkingForStasis = false;     // 정지 상태 체크 진행 여부

    private Vector3 startPos;                   // 발사 시작 위치
    private Rigidbody rb;                       // 리지드바디 컴포넌트
    private bool isDragging = false;            // 드래그 중 여부
    private LineRenderer lineRenderer;          // 조준선 표시용 라인 렌더러

    private bool hasBeenShot = false;           // 공이 실제로 발사되었는지 여부

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // 인스펙터에서 초기 위치가 지정되어 있으면 해당 위치로 설정
        if (initialPosition != Vector3.zero)
        {
            transform.position = initialPosition;
        }
        startPos = transform.position;

        // 조준 표시를 위한 라인 렌더러 초기화
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
        lineRenderer.startWidth = 0.3f;
        lineRenderer.endWidth = 0.3f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.blue;
        lineRenderer.endColor = Color.blue;
    }

    // 마우스 클릭 시 드래그 시작 준비
    private void OnMouseDown()
    {
        // 공이 움직이고 있으면 드래그를 시작하지 않음
        if (rb.linearVelocity.sqrMagnitude > 0.1f)
            return;

        // 물리 효과 일시 중지 및 드래그 시작
        rb.isKinematic = true;
        isDragging = true;
        startPos = transform.position;

        // 조준선 초기화
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, startPos);
    }

    // 드래그 중 공의 위치 및 조준선 업데이트
    private void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mousePos = GetMouseWorldPosition();
        Vector3 dragVector = mousePos - startPos;
        // 최대 드래그 거리 제한
        dragVector = Vector3.ClampMagnitude(dragVector, maxDragDistance);

        // 드래그한 위치로 공 이동
        transform.position = startPos + dragVector;

        // 드래그 반대 방향을 발사 방향으로 하여 조준선 업데이트
        Vector3 direction = -dragVector.normalized;
        Vector3 indicatorEnd = startPos + direction * lineLength;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, indicatorEnd);
    }

    // 마우스 클릭 해제 시 공 발사
    private void OnMouseUp()
    {
        if (!isDragging) return;

        // 드래그 종료 처리 및 조준선 제거
        isDragging = false;
        lineRenderer.positionCount = 0;

        // 드래그 벡터의 역방향으로 발사 (드래그 방향과 반대)
        Vector3 dragVector = transform.position - startPos;
        Vector3 shootDirection = -dragVector.normalized;

        // 물리 효과 재개 및 임펄스 힘 적용
        rb.isKinematic = false;
        rb.AddForce(shootDirection * forceMultiplier, ForceMode.Impulse);

        // 발사 완료 상태 업데이트
        hasBeenShot = true;
    }

    private void Update()
    {
        if (!shotCompleted && hasBeenShot && !isDragging && !rb.isKinematic)
        {
            if (rb.linearVelocity.sqrMagnitude < 0.01f && !checkingForStasis)
            {
                StartCoroutine(CheckStasis());
            }
        }
    }

    // 공이 정지 상태에 머무를 경우 턴 실패로 처리하는 코루틴
    private IEnumerator CheckStasis()
    {
        checkingForStasis = true;
        yield return new WaitForSeconds(1f);

        if (!shotCompleted && hasBeenShot && !isDragging && !rb.isKinematic &&
            rb.linearVelocity.sqrMagnitude < 0.01f)
        {
            // 턴 실패 처리 후 공 제거
            ShotGameManager.instance.EndTurn(false);
            Destroy(gameObject);
        }
        checkingForStasis = false;
    }

    // 마우스 위치를 월드 좌표로 변환
    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0, startPos.y, 0));
        if (plane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }
        return startPos;
    }

    // 충돌 처리: 벽 충돌 시 반사, 장애물 충돌 시 조건 만족하면 장애물 제거
    private void OnCollisionEnter(Collision collision)
    {
        // 발사 전이거나 턴이 완료된 상태면 충돌 무시
        if (!hasBeenShot || shotCompleted)
            return;

        // 벽과의 충돌 시 반사 적용
        if (collision.gameObject.CompareTag("Wall"))
        {
            bounceCount++;
            float currentSpeed = rb.linearVelocity.magnitude;
            Vector3 currentDirection = rb.linearVelocity.normalized;

            // y축 성분 제거하여 위로 튀는거 방지
            currentDirection.y = 0f;
            if (currentDirection != Vector3.zero)
                currentDirection = currentDirection.normalized;
            rb.linearVelocity = currentDirection * (currentSpeed * bounceMultiplier);
        }
        // 장애물과 충돌 시, 벽에 2번 이상 튀면 장애물 제거 가능, 
        // 장애물 제거시 턴 종료
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (bounceCount >= 2)
            {
                shotCompleted = true;
                Destroy(collision.gameObject);
                ShotGameManager.instance.EndTurn(true);
                Destroy(gameObject);
            }
        }
    }
}

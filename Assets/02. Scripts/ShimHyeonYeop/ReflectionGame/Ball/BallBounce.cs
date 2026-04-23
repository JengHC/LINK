using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

public class BallBounce : NetworkBehaviour
{
    public float bounceForce = 13f; // 공이 튕기는 힘
    private Rigidbody rb;
    public List<Transform> respawnPoints; // 랜덤 리스폰 포인트 리스트

    //public TextMeshProUGUI ballDropText; // 중력 활성화 카운트다운 표시용 TMP UI


    private void OnTriggerEnter(Collider other)
    {
        if (!IsHost)
        {
            return;
        }

        if (other.CompareTag("Player")) // Player랑 부딪히면 튕기게
        {
            Debug.Log("헤딩 성공!");
            Vector3 reflectDir = 7 * (rb.transform.position - other.transform.position);

            // 기존 속도를 초기화하고 Y축 방향으로 일정한 힘을 줌
            rb.linearVelocity = new Vector3(reflectDir.x, bounceForce, reflectDir.z);

            ((ReflectionGameManager)BaseGameManager.Instance).AddScore(1); // 성공횟수 증가
        }
        if (other.CompareTag("Plane") || other.CompareTag("Wall")) // 바닥이나 벽에 닿으면 게임오버
        {
            BaseGameManager.Instance.SendGameOverServerRpc();
        }
    }

    public void Initiate()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
        rb.linearVelocity = Vector3.zero; // 초기화
        rb.useGravity = false; // 중력 비활성화
    }

    public void EnableGravity()
    {
        rb.useGravity = true; // 중력 다시 활성화
    }
}

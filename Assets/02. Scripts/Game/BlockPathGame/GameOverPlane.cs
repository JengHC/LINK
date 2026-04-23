using UnityEngine;

public class GameOverPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("충돌 발생");
        if (other.CompareTag("BlockPathGameEnemy"))
        {
            Debug.Log("적임ㅋ");
            BaseGameManager.Instance.SendGameOverServerRpc();
        }
            Debug.Log("적이 아님ㅋ");
    }
}

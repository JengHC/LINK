using UnityEngine;

/// <summary>
///  공이 이곳에 닿으면 클리어
/// </summary>
public class GoalZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MiniGolfGameManager.Instance.GoalEvent?.Invoke();
        }
    }
}

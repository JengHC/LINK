using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public Status status;
    private int currentHp;

    // 체력 변경 시 (현재 체력, 최대 체력)을 알리는 이벤트
    public UnityEvent<int, int> OnHealthChanged;

    [SerializeField] private GameObject gameWinPanel;

    private void Start()
    {
        // ScriptableObject의 MaxHealth로 현재 체력을 초기화
        currentHp = status.MaxHealth;

        OnHealthChanged?.Invoke(currentHp, status.MaxHealth);
    }

    public int CurrentHP { get { return currentHp; } }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        OnHealthChanged?.Invoke(currentHp, status.MaxHealth);
        if (currentHp <= 0)
        {
            // 사망 처리
            Die();
        }
    }

    private void Die()
    {
        Time.timeScale = 0f;

        if (gameWinPanel != null)
        {
            gameWinPanel.SetActive(true);
        }

        // 오브젝트 파괴
        Destroy(gameObject);
    }
}

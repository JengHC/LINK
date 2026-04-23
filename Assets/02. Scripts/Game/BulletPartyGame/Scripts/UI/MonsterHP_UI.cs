using UnityEngine;
using UnityEngine.UI;

public class MonsterHP_UI : MonoBehaviour
{
    // UI Image 컴포넌트로, fillAmount 값으로 HP바의 비율을 표현
    public Image healthFillImage;

    private Health health;

    private void Start()
    {
        // 같은 오브젝트에 붙은 Health 스크립트를 가져옴
        health = GetComponent<Health>();

        // 체력 변경 이벤트를 구독하여 HP바 업데이트
        if (health != null)
            health.OnHealthChanged.AddListener(UpdateHealthBar);
    }

    // 이벤트 핸들러: current와 max를 받아 fillAmount를 갱신
    public void UpdateHealthBar(int current, int max)
    {
        float ratio = (float)current / max;
        healthFillImage.fillAmount = ratio;
    }
}

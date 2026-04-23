using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CooldownUI : MonoBehaviour
{
    float cool;
    public Image cooldownCircleImage; // 쿨타임 피드백 TMP

    private void Update()
    {
        if (cool <= 0)
        {
            gameObject.SetActive(false);
            return;
        }
        cool -= Time.deltaTime;
        cooldownCircleImage.fillAmount = cool / 1.5f;
    }

    public void SetActive(float activeTime)
    {
        gameObject.SetActive(true);
        cool = activeTime;
    }
}

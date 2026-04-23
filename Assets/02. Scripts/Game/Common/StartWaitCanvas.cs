using TMPro;
using UnityEngine;

public class StartWaitCanvas : MonoBehaviour
{
    float activeSecond;
    [SerializeField] TextMeshProUGUI secondTmp;

    public void ShowWaitCanvas(float second)
    {
        gameObject.SetActive(true);
        activeSecond = second;

    }

    private void Update()
    {
        if (activeSecond < 0)
        {
            gameObject.SetActive(false);
            return;
        }
        secondTmp.text = ((int)activeSecond).ToString();
        activeSecond -= Time.deltaTime;
    }
}

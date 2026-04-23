using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [SerializeField] float timeLimit = 90f;
    float timer = 0f;
    public TMP_Text timerText;

    void Start()
    {
        //if (BulletPartyGameManager.Instance.gameOverPanel != null)
        //{
        //    // 게임 시작 시 게임 오버 패널 숨기기
        //    BulletPartyGameManager.Instance.gameOverPanel.SetActive(false);
        //}
        if (timerText == null)
        {
            Debug.LogError("Timer Text UI 요소가 할당되지 않았습니다!");
        }
    }

    void Update()
    {
        //if (BulletPartyGameManager.Instance.isGameOver)
        //    return;

        timer += Time.deltaTime;
        float timeRemaining = Mathf.Max(timeLimit - timer, 0f);
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timeLimit <= timer)
        {
            if (BaseGameManager.Instance.isGameClear)
            {
                return;
            }
            BaseGameManager.Instance.SendGameOverServerRpc();
        }

        // 시간이 되면 Monster 태그를 가진 오브젝트가 남아있는지 확인
    }

    public void ResetTime()
    {
        timer = 0;
    }
}

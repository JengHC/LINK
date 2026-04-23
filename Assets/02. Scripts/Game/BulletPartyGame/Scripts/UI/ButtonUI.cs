using UnityEngine;

public class ButtonUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameWinPanel;

    // 게임 오버 패널을 비활성화하는 버튼 이벤트 메서드
    public void ExitButtonPressed()
    {
        if (gameOverPanel != null)
        {
            Debug.Log("Exit 버튼 클릭됨 - 게임 오버 패널을 비활성화합니다.");
            gameOverPanel.SetActive(false);
        }
    }

    // 게임 승리 패널을 비활성화하는 버튼 이벤트 메서드
    public void GameWinExitButtonPressed()
    {
        if (gameWinPanel != null)
        {
            Debug.Log("Exit 버튼 클릭됨 - 게임 승리 패널을 비활성화합니다.");
            gameWinPanel.SetActive(false);
        }
    }
}

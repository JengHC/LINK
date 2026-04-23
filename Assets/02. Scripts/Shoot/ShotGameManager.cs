using TMPro;
using UnityEngine;

public class ShotGameManager : MonoBehaviour
{
    public static ShotGameManager instance;

    [Header("플레이어 설정")]
    public GameObject playerPrefab;
    // 오각형 필드의 각 꼭짓점에 해당하는 플레이어 스폰 위치 배열 (5개의 Transform 할당)
    public Transform[] playerSpawnPoints;
    private int currentTurn = 0;  // 현재 턴 인덱스

    public int totalObstacles = 5;  // 제거해야 할 총 장애물 개수

    private int shotsUsed = 0;          // 시도한 총 발사 횟수
    private int obstaclesRemoved = 0;   // 제거한 장애물 수
    private GameObject currentPlayer;

    public int maxTurns = 5;            // 최대 턴 수
    //private int turnCount = 0;          // 사용한 턴 수

    [Header("게임 타이머")]
    public float gameTime = 60f;        // 게임 시작 시 주어진 시간
    private float remainingTime;
    public TMP_Text timerText;          // UI 타이머 텍스트

    private bool isGameOver = false;    // 게임 종료 여부

    private void Awake()
    {
        // 싱글톤 인스턴스 설정
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // 게임 초기화 및 시작
        StartGame();
    }

    private void Update()
    {
        // 게임 진행 중 타이머 업데이트
        if (!isGameOver && remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            UpdateTimerUI();

            if (remainingTime <= 0)
            {
                EndGame();
            }
        }
    }

    // 게임 초기화 및 시작 처리
    public void StartGame()
    {
        isGameOver = false;
        shotsUsed = 0;
        obstaclesRemoved = 0;
        remainingTime = gameTime;

        // 기존 플레이어 오브젝트 제거
        GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null)
        {
            Destroy(existingPlayer);
        }

        currentTurn = 0; // 턴 초기화
        SpawnPlayer();
        UpdateTimerUI();
    }

    // 타이머 UI 업데이트
    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    // 턴 종료 처리 (성공 여부에 따라 장애물 제거 수 업데이트)
    public void EndTurn(bool success)
    {
        shotsUsed++;

        if (success)
        {
            obstaclesRemoved++;
            // 성공 시에는 다음 스폰 포인트로 이동 (순환 방식)
            currentTurn = (currentTurn + 1) % playerSpawnPoints.Length;
        }
        else
        {
            // 실패 시에는 항상 첫 번째 스폰 포인트로 재설정
            currentTurn = 0;
        }

        // 모든 장애물이 제거되면 게임 종료 처리
        if (obstaclesRemoved >= totalObstacles)
        {
            EndGame();
            return;
        }

        SpawnPlayer();
    }

    // 플레이어 공 스폰 처리
    private void SpawnPlayer()
    {
        // 플레이어 프리팹과 스폰 위치 확인
        if (playerPrefab == null || playerSpawnPoints == null || playerSpawnPoints.Length == 0)
        {
            return;
        }
        Transform spawnPoint = playerSpawnPoints[currentTurn];
        currentPlayer = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    // 게임 종료 처리
    private void EndGame()
    {
        isGameOver = true;
    }
}

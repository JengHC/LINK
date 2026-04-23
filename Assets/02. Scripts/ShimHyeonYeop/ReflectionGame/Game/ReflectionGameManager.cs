using UnityEngine;
using TMPro;
using Unity.Netcode; // TextMeshPro 사용
using System.Collections;

public class ReflectionGameManager : BaseGameManager
{
    private int score = 0; // 점수 변수
    public int winScore = 10; // 점수 변수

    public TextMeshProUGUI scoreText; // score 텍스트 연결
    public TextMeshProUGUI winText;

    [SerializeField] NetworkObject ballPrefab;
    [SerializeField] BallMarker ballMarker;

    public CooldownUI cooldownUI;

    NetworkObject ballObj;

    private void Start()
    {
        UpdateScoreClientRpc(0); // 초기 점수 업데이트
        winText.text = $"목표 횟수: {winScore}";
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreClientRpc(score);
        if (score >= winScore)
        {
            GameClear();
        }
    }

    [ClientRpc]
    void UpdateScoreClientRpc(int modifiedScore)
    {
        scoreText.text = "튕긴 횟수: " + modifiedScore.ToString();
    }

    public void ResetScore()
    {
        score = 0; // 점수 초기화
        UpdateScoreClientRpc(score); // UI 업데이트
    }

    public override void GameRoutine()
    {
        StartCoroutine(ReflectionGameRoutine());
    }

    IEnumerator ReflectionGameRoutine()
    {
        if (ballObj != null)
        {
            ballObj.Despawn();
        }
        ballObj = NetworkManager.SpawnManager.InstantiateAndSpawn(ballPrefab, position: new Vector3(0,10,0));

        SetBallMarkerClientRpc();

        BallBounce ball = ballObj.GetComponent<BallBounce>();
        ball.Initiate();
        yield return new WaitForSeconds(3f);
        ball.EnableGravity();
    }

    [ClientRpc]
    void SetBallMarkerClientRpc()
    {
        Transform ballTransform = FindFirstObjectByType<BallBounce>().transform;
        ballMarker.SetBall(ballTransform); 
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        //OnGameStartHandler +=
        OnGameStopHandler += DestroyExistingBall;
        OnGameStartHandler += ResetScore;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        OnGameStopHandler -= DestroyExistingBall;
        OnGameStartHandler -= ResetScore;
    }

    void DestroyExistingBall()
    {
        if (ballObj != null)
        {
            ballObj.Despawn();
        }
    }
}

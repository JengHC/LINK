using System;
using UnityEngine;

/// <summary>
/// 골프 미니게임 관리 매니저
/// </summary>
public class MiniGolfGameManager : MonoBehaviour
{
    public static MiniGolfGameManager Instance { get => instance; }
    private static MiniGolfGameManager instance;

    /// <summary>
    ///  골프공
    /// </summary>
    [SerializeField] GameObject Ball;

    /// <summary>
    ///  재시작 시 스폰 위치
    /// </summary>
    [SerializeField] Transform SpawnZone;

    /// <summary>
    /// 목표 지점 도달 이벤트
    /// </summary>
    public Action GoalEvent;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if(GoalEvent == null)
            {
                GoalEvent += OnGameClear;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 게임 재시작
    /// </summary>
    public void RestartGame()
    {
        if(Ball != null && SpawnZone != null)
        {
            Ball.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            Ball.transform.position = SpawnZone.position;

            Debug.Log("Restart Game");
        }
    }

    /// <summary>
    /// 게임 성공
    /// </summary>
    private void OnGameClear()
    {
        Debug.Log("Golf Game Clear");
    }
}

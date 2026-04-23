using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 폭탄피하기 미니게임 관리 매니저
/// 3*3 공간 안에 n초 후 터지는 폭탄 m개가 스폰되고, 총 k번 통과해야한다
/// 기본 옵션: 3*3 공간 안에 5초 후 터지는 폭탄 4개가 스폰되고, 총 4번 통과해야한다.
/// 테스트 해보고 적절하게 난이도 수정합시다~
/// </summary>
public class AvoidBombGameManager : BaseGameManager
{
    /// <summary>
    /// 폭탄이 스폰 된 후 n초 후 터진다
    /// </summary>
    [SerializeField] int BombExplosionDelay = 5;

    /// <summary>
    /// 한 라운드에 폭탄이 m개 생성된다, 3*3 공간에 5명이 플레이하기 때문에 4를 초과할 수 없다.
    /// </summary>
    [SerializeField] int BombCount = 4;

    /// <summary>
    /// 총 k번 폭탄 웨이브 회피에 성공하면 클리어한다.
    /// </summary>
    [SerializeField] int SuccessGoalCount = 4;

    /// <summary>
    /// 한 폭탄 라운드 클리어 후 다음 라운드 까지 대기 시간
    /// </summary>
    [SerializeField] int RoundDelay = 5;

    /// <summary>
    ///  2명 이상 들어가면 실패하는 바닥들의 정보
    ///  게임 시작 시 플레이어 스폰 위치나 폭탄 스폰 위치에 사용한다.
    /// </summary>
    [SerializeField] GameObject[] Floors;
    List<DetectionFloor> detectionFloors;

    /// <summary>
    /// 각 플레이어들
    /// </summary>
    [SerializeField] GameObject[] Players;

    /// <summary>
    /// 폭탄 프리팹
    /// </summary>
    [SerializeField] GameObject TimeBombPrefab;

    /// <summary>
    ///  폭탄 점화 소리
    /// </summary>
    [SerializeField] AudioClip BombIgniteSound;

    /// <summary>
    /// 폭탄 폭발 소리
    /// </summary>
    [SerializeField] AudioClip BombExplosionSound;

    /// <summary>
    /// 폭탄 폭발 이펙트
    /// </summary>
    [SerializeField] GameObject _explosionEffect;

    public  GameObject ExplosionEffect { get => _explosionEffect; }

    /// <summary>
    ///  현재 성공 횟수, SuccessGoalCount에 도달하면 클리어
    /// </summary>
    public int CurrentSuccessCount { get => currentSuccessCount; }

    private int currentSuccessCount = 0;

    /// <summary>
    ///  현재 생성되어있는 폭탄들을 저장해 둘 곳
    ///  게임 재시작 할 때 기존 생성되어있는 폭탄들 지울 때 사용함
    /// </summary>
    private List<GameObject> bombList = new List<GameObject>();

    //public static AvoidBombGameManager Instance { get => instance; }
    //private static AvoidBombGameManager instance;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        detectionFloors = new List<DetectionFloor>();
        foreach (GameObject go in Floors)
        {
            detectionFloors.Add(go.GetComponent<DetectionFloor>());
        }

        OnGameStopHandler += DestroyAllBomb;
        OnGameStopHandler += AllowAllPlayer;
        OnGameStartHandler += SetCurrentSuccessZero;
    }

    private void AllowOnePlayer()
    {
        AllowOnePlayerClientRpc();
    }

    [ClientRpc]
    void AllowOnePlayerClientRpc()
    {
        foreach (DetectionFloor floor in detectionFloors)
        {
            floor.SetPlayerLimit(1);
        }
    }

    private void AllowAllPlayer()
    {
        foreach (DetectionFloor floor in detectionFloors)
        {
            floor.SetPlayerLimit(5);
        }

    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        OnGameStopHandler -= DestroyAllBomb;
        OnGameStopHandler -= AllowAllPlayer;
        OnGameStartHandler -= SetCurrentSuccessZero;
    }

    private void SetCurrentSuccessZero()
    {
        SetCurrentSuccessZeroClientRpc();
    }

    [ClientRpc]
    void SetCurrentSuccessZeroClientRpc()
    {
        currentSuccessCount = 0;
    }

    //private void Awake()
    //{
    //    if (instance == null)
    //    {
    //        instance = this;
    //        DontDestroyOnLoad(gameObject);
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    //private void Start()
    //{
    //    StartMiniGame();
    //}

    /// <summary>
    /// 처음 시작 할때 혹은 실패 등으로 게임을 다시 시작할때 호출
    /// </summary>
    //public void StartMiniGame()
    //{
    //    Debug.Assert(BombCount <= 4, "폭탄이 클리어 불가능한 수로 설정되었습니다");
    //    //ShowTutorialText();

    //    currentSuccessCount = 0;

    //    //SpawnPlayers();

    //    StopAllCoroutines();
    //    StartCoroutine(GameCoroutine());
    //}

    //public void RestartMiniGame()
    //{
    //    DestroyAllBomb();
    //    StartMiniGame();
    //}

    /// <summary>
    /// 게임 메인 코루틴, SuccessGoalCount에 도달할 때 까지 폭탄을 생성하고, 성공횟수를 카운팅한다
    /// </summary>
    /// <returns></returns>
    IEnumerator GameCoroutine()
    {
        AllowOnePlayer();
        while (currentSuccessCount < SuccessGoalCount)
        {
            // RoundDelay초 만큼 기다린 후
            yield return new WaitForSeconds(RoundDelay);
            // 폭탄 스폰
            SpawnBomb();

            // 폭탄 터질 때 까지 기다리기
            yield return new WaitForSeconds(BombExplosionDelay);

            // 폭발 소리 출력
            PlayAudioClip(BombExplosionSound);

            // 성공 카운트 +1
            currentSuccessCount++;
        }

        yield return new WaitForSeconds(2f);

        if (!isGameOver) {
            GameClear();
        }
        // 게임 클리어
        //OnGameClear();
    }

    /// <summary>
    /// 플레이어들을 적절한 위치에 랜덤 스폰한다.
    /// </summary>
    //private void SpawnPlayers()
    //{
    //    var randomValues = RandomUtil.Sample(0, 9, Players.Length);

    //    for (int i = 0; i < Players.Length; i++)
    //    {
    //        Players[i].transform.position = new Vector3(Floors[randomValues[i]].transform.position.x, 1, Floors[randomValues[i]].transform.position.z);

    //        // 위치 재배 움직임 방지
    //        if (Players[i].TryGetComponent<PlayerController>(out var playerController))
    //        {
    //            playerController.ResetTargetPosition();
    //        };
    //    }
    //}

    /// <summary>
    /// 깔려있는 모든 폭탄을 없앤다
    /// </summary>
    private void DestroyAllBomb()
    {
        DestroyAllBombClientRpc();
    }

    [ClientRpc]
     void DestroyAllBombClientRpc()
    {
        if (bombList.Count == 0) return;

        for (int i = bombList.Count - 1; i >= 0; i--)
        {
            var bomb = bombList[i];
            bombList.Remove(bomb);
            Destroy(bomb);
        }
    }

    /// <summary>
    ///  bombCount개 만큼 폭탄을 랜덤생성한다
    /// </summary>
    public void SpawnBomb()
    {
        List<int> randomValues = RandomUtil.Sample(0, 9, BombCount);
        int[] values = randomValues.ToArray();
        SpawnBombClientRpc(values);

    }
    [ClientRpc]
    void SpawnBombClientRpc(int[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            var bomb = Instantiate(TimeBombPrefab, new Vector3(Floors[values[i]].transform.position.x, 1, Floors[values[i]].transform.position.z), Quaternion.identity);
            bombList.Add(bomb);
            bomb.GetComponent<TimeBomb>().StartBomb(BombExplosionDelay);
        }

        // 폭탄 점화 소리 출력
        PlayAudioClip(BombIgniteSound);
    }

    /// <summary>
    /// 소리 출력용
    /// </summary>
    /// <param name="audioClip"></param>
    private void PlayAudioClip(AudioClip audioClip)
    {
        if (TryGetComponent<AudioSource>(out var audioSource))
        {
            audioSource.PlayOneShot(audioClip);
        }
    }

    /// <summary>
    /// 게임 성공
    /// </summary>
    private void OnGameClear()
    {
    }

    //private void ShowTutorialText()
    //{
    //    ShowTextMenager.Instance.ShowAlertText("폭탄을 피하세요!\n격자 한 칸에는 한 명만 들어갈 수 있습니다");
    //}

    public override void GameRoutine()
    {
        StartCoroutine(GameCoroutine());
    }
}

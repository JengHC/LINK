using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public abstract class BaseGameManager : NetworkBehaviour
{
    #region 싱글톤 처리
    private static BaseGameManager instance;

    public static BaseGameManager Instance
    {
        get
        {
            return instance;
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    //public GameObject playerPrefab;
    public NetworkObject playerNetworkPrefab;

    public GameName gameName;

    public string gameTitle;
    public string description;
    [SerializeField] GameObject gameOverCanvas;

    public event Action OnGameStartHandler;
    public event Action OnGameStopHandler;

    public bool isGameOver;
    public bool isGameClear;

    private int restartVotes = 0;
    [SerializeField] private int requiredVotes = 3;
    private bool voted;

    [SerializeField] StartWaitCanvas startWaitCanvas;
    [SerializeField] InstructionCanvas instructionCanvas;

    public List<Vector3> startPositions;

    [SerializeField] ColorIndicator playerIndicator;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        instructionCanvas.SetGameTmp(gameTitle, description);

        playerIndicator.SetColor((int)NetworkManager.Singleton.LocalClientId);

        CreatePlayerCharacterServerRpc(NetworkManager.Singleton.LocalClientId);

        OnGameStopHandler?.Invoke();

        ShowInsturction();

        if (IsHost)
        {
            StartGame(false);
        }
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ShowInsturction();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (isGameClear)
            {
                return;
            }
            if (!voted)
            {
                voted = true;
                VoteRestartSignalServerRpc();
            }
        }
        if (!IsHost)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Backslash))
        {
            GameClear();
        }
    }
    public abstract void GameRoutine();

    [ServerRpc(RequireOwnership = false)]
    void CreatePlayerCharacterServerRpc(ulong userClientId)
    {
        HandleCreatePlayerCharacter(userClientId);
    }

    void HandleCreatePlayerCharacter(ulong userClientId)
    {
        Debug.Log("CreatePlayerCharacterServerRpc불림: " + userClientId);
        NetworkManager.SpawnManager.InstantiateAndSpawn(playerNetworkPrefab, ownerClientId: userClientId);
    }

    //  호스트만 부르기 가능. 호스트가 클라이언트들에게 게임오버 창을 띄우도록 함.
    [ServerRpc(RequireOwnership = false)]
    public void SendGameOverServerRpc()
    {
        if (isGameClear)
        {
            return;
        }
        if (isGameOver)
        {
            return;
        }
        isGameOver = true;
        HandleGameOver();
    }

    //  호스트만 부름.
    void HandleGameOver()
    {
        ShowGameOverClientRpc();

        if (IsHost)
        {
            OnGameStopHandler?.Invoke();
            StopAllCoroutines();
        }
    }

    [ClientRpc]
    //  게임 오버시 모든 클라이언트가 수행. 게임오버 창 띄우기
    private void ShowGameOverClientRpc()
    {
        gameOverCanvas.SetActive(true);
        startWaitCanvas.gameObject.SetActive(false);
    }

    [ServerRpc(RequireOwnership = false)]
    void VoteRestartSignalServerRpc()
    {
        if (isGameClear)
        {
            return;
        }
        restartVotes++;
        Debug.Log($"현재 재시작 투표 수: {restartVotes}");
        //  위 부분은 List에 자기 번호를 담는 것으로 수정해야 함.

        //  List로 투표자 번호 담고, Show로 표시하기까지 해야함
        //  모든 클라이언트에게 요청 수 변경 표시 함수 부르기
        ShowVotedPlayerClientRpc();

        if (restartVotes >= requiredVotes)
        {
            Debug.Log("재시작 투표 수가 요구 수치 이상.");
            if (IsHost)
            {
                restartVotes = 0;
                HandleGameOver();
                HandleRestart();
                ShowVotedPlayerClientRpc();
            }
        }
    }

    [ClientRpc]
    void ShowVotedPlayerClientRpc()
    {
        Debug.Log("투표한 클라이언트 바뀜.");
        //  프리펩 이용해서 투표자 List 구성하기
    }

    //  호스트만 부름
    void HandleRestart()
    {
        HandleRestartClientRpc(); 
        
        if (IsHost)
        {
            StartGame(true);
        }
    }

    [ClientRpc]
    void HandleRestartClientRpc()
    {
        voted = false;
        gameOverCanvas.SetActive(false);
    }

    //  호스트만 부름
    void StartGame(bool showRestartCanvas)
    {
        if (showRestartCanvas) { 
            ShowRestartCanvasClientRpc();
        }
        StartCoroutine(GameStartAfter3s());
    }

    [ClientRpc]
    void ShowRestartCanvasClientRpc()
    {
        startWaitCanvas.ShowWaitCanvas(3f);
    }

    IEnumerator GameStartAfter3s()
    {
        yield return new WaitForSeconds(3f);
        OnGameStartHandler?.Invoke();
        isGameOver = false;
        GameRoutine();
    }
    void ShowInsturction()
    {
        instructionCanvas.ShowInstructionCanvas(2f);
    }

    public void GameClear()
    {
        if (!IsHost)
        {
            return;
        }

        if (isGameClear)
        {
            return;
        }
        isGameClear = true;
        OnGameStopHandler?.Invoke();

        if (IsHost)
        {
            StopAllCoroutines();
            OnGameStopHandler?.Invoke();
            //  게임 셀렉트 매니저에서 무언가 하도록 처리하기
            GameSelectManager.Instance.GameClear(gameName);
        }
    }

}

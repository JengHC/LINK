using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSelectManager : NetworkBehaviour
{
    #region 싱글톤 처리
    private static GameSelectManager instance;

    public static GameSelectManager Instance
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

    HashSet<GameName> clearedGames;

    [SerializeField] GameSelectCanvas gameSelectCanvas;
    [SerializeField] GameClearCanvas gameClearCanvas;
    //  이렇게 하면 씬 로딩됐을 때 어떻게 될 지..?
    //  돈 디스트로이 하면 될 지 고민.
    

    //  모든 클라이언트가 게임 이름을 알도록 수행.
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        clearedGames = ClearedGames.Instance.clearedGames;

        gameSelectCanvas.SetNames();
        gameSelectCanvas.HandleClearedGames(clearedGames);
    }

    //  호스트만 다음 게임 랜덤으로 받을 때 사용.
    public GameName? GetRandomGame()
    {
        if (clearedGames.Count >= Enum.GetValues(typeof(GameName)).Length)
        {
            Debug.LogError("더이상 플레이 할 게임이 없는뎁쇼..?");
            //  우승처리해야함
            return null;
        }

        // while(true)대신 1000번까지만 돌도록 함. 
        for (int i = 0; i < 1000; ++i)
        {
            int randIdx = UnityEngine.Random.Range(0, Enum.GetValues(typeof(GameName)).Length);
            if (clearedGames.Add((GameName)randIdx)){
                return (GameName)randIdx;
            }
        }
        Debug.LogError("GameSelectManager.GetRandomGame에러, 1000번 이상 돌아요.");
        return null;
    }


    //  호스트만 이쪽으로 들어옴.
    public void GameClear(GameName gameName)
    {
        ActiveClearCanvasClientRpc();
        
        clearedGames.Add(gameName);
        UpdateClearedGames(clearedGames);

        gameClearCanvas.EnableSelectButtons();
    }
    public void ShowFirstSelectType()
    {
        ActiveClearCanvasClientRpc();

        gameClearCanvas.EnableSelectButtons();
    }

    void UpdateClearedGames(HashSet<GameName> clearedGames)
    {
        bool[] clearedGamesIndex = new bool[10];
        foreach (GameName gameName in clearedGames)
        {
            clearedGamesIndex[(int)gameName] = true;
        }
        UpdateClearedGamesClientRpc(clearedGamesIndex);
    }

    [ClientRpc]
    void UpdateClearedGamesClientRpc(bool[] clearedGameIndex)
    {
        int length = clearedGameIndex.Length;
        for (int i = 0; i < length; ++i)
        {
            if (clearedGameIndex[i])
            {
                clearedGames.Add((GameName)i);
            }
        }
    }

    [ClientRpc]
    void ActiveClearCanvasClientRpc()
    {
        Debug.Log("클라이언트RPC수행");
        gameClearCanvas.gameObject.SetActive(true);
    }

    public void HandleGameSelectMethodSelected(GameSelectMethod gameSelectMethod)
    {
        ShowSelectedClientRpc(gameSelectMethod);
    }

    [ClientRpc]
    void ShowSelectedClientRpc(GameSelectMethod gameSelectMethod)
    {
        gameClearCanvas.ShowSelected(gameSelectMethod);
    }

    //  모든 클라이언트들에서 수행 됨(클라이언트 Rpc에서 이어서 수행됨)
    public void ActiveSelectCanvas(GameSelectMethod gameSelectMethod)
    {
        gameSelectCanvas.SelectCanvasActive();
        gameSelectCanvas.HandleClearedGames(clearedGames);

        if (IsHost)
        {
            switch (gameSelectMethod)
            {
                case GameSelectMethod.Select:
                    gameSelectCanvas.EnableClicks(clearedGames);
                    break;
                case GameSelectMethod.Random:
                    GameName? nextGame = GetRandomGame();
                    if (nextGame != null)
                    {
                        gameSelectCanvas.gameSelectList[(int)nextGame].OnGameClick();
                    }
                    break;
                default:
                    Debug.Log("여기는 어떻게..");
                    break;
            }
        }
    }
    public void HandleGameSelected(GameName gameName)
    {
        gameSelectCanvas.AllClickDisable();
        GameSelectedClientRpc(gameName);

        StartCoroutine(NetworkSceneLoad(gameName));
    }

    IEnumerator NetworkSceneLoad(GameName gameName)
    {
        List<NetworkObject> spawnedObjects = NetworkManager.Singleton.SpawnManager.SpawnedObjectsList.ToList();

        foreach (NetworkObject obj in spawnedObjects)
        {   
            if (obj != null && obj != this.NetworkObject)
            {
                obj.Despawn();
            }
        }
        yield return new WaitForSeconds(2f);
        NetworkManager.Singleton.SceneManager.LoadScene(gameName.ToString(), LoadSceneMode.Single);
    }

    [ClientRpc]
    public void GameSelectedClientRpc(GameName gameName)
    {
        gameSelectCanvas.ShowSelectedGame(gameName);
    }

}



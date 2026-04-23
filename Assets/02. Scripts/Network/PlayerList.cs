using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class PlayerList : MonoBehaviour
{
    [SerializeField] GameObject playerItemPrefab;
    [SerializeField] Transform playerItemParent;

    List<GameObject> currentPlayers = new List<GameObject>();

    //public async void UpdatePlayerList(string lobbyId)
    //{
    //    DeleteCurrentPlayers();
    //    Lobby lobby = await LobbyService.Instance.GetLobbyAsync(lobbyId);

    //    foreach (Player player in lobby.Players)
    //    {
    //        if (player.Data["PlayerName"] == null)
    //        {
    //            Debug.Log("플레이어 이름이 Null이래요!! 왜지?");
    //            continue;
    //        }
    //        Debug.Log("플레이어: " + player + "\n"
    //            + player.Data["PlayerName"].Value);
    //        GameObject go = Instantiate(playerItemPrefab, playerItemParent);
    //        currentPlayers.Add(go);
    //        go.GetComponent<PlayerItem>().SetItem(player.Data["PlayerName"].Value);
    //    }
    //}
    public async void UpdatePlayerList(string lobbyId)
    {
        int retryCount = 0;
        const int maxRetries = 10;

        while (retryCount < maxRetries)
        {
            try
            {
                Lobby lobby = await LobbyService.Instance.GetLobbyAsync(lobbyId);
                DeleteCurrentPlayers();

                foreach (Player player in lobby.Players)
                {
                    if (player.Data["PlayerName"] == null)
                    {
                        Debug.Log("플레이어 이름이 Null이래요!! 왜지?");
                        continue;
                    }
                    Debug.Log("플레이어: " + player + "\n"
                        + player.Data["PlayerName"].Value);
                    GameObject go = Instantiate(playerItemPrefab, playerItemParent);
                    currentPlayers.Add(go);
                    go.GetComponent<PlayerItem>().SetItem(player.Data["PlayerName"].Value);
                }
                return; // 성공하면 반복문 종료
            }
            catch (Exception e)
            {
                retryCount++;
                Debug.LogWarning($"Too Many Requests! {retryCount}/{maxRetries}초 후 재시도...");
                await Task.Delay(1000); // 1초 대기 후 재시도

                Debug.LogException(e);
            }
        }

        Debug.LogError("최대 재시도 횟수(10회) 초과! 로비 정보를 가져올 수 없습니다.");
    }

    void DeleteCurrentPlayers()
    {
        foreach(GameObject go in currentPlayers)
        {
            Destroy(go);
        }
        currentPlayers.Clear();
    }
}

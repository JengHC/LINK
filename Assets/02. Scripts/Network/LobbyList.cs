using System.Collections.Generic;
using Unity.Services.Lobbies.Models;
using Unity.Services.Lobbies;
using UnityEngine;
using Unity.Services.Authentication;

public class LobbyList : MonoBehaviour
{
    [SerializeField] LobbyItem lobbyItemPrefab;
    [SerializeField] Transform lobbyItemParent;

    bool isRefreshing;
    bool isJoining;

    void OnEnable()
    {
        //RefreshLobbyItemList();
    }

    public async void RefreshLobbyItemList()
    {
        if (Authenticator.state != AuthState.Authenticated)
        {
            return;
        }

        if (isRefreshing)
        {
            return;
        }
        isRefreshing = true;

        try
        {
            QueryLobbiesOptions options = new QueryLobbiesOptions();
            options.Count = 25;
            options.Filters = new List<QueryFilter>
            {
                new QueryFilter(
                    QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT),
                new QueryFilter(
                    QueryFilter.FieldOptions.IsLocked, "0", QueryFilter.OpOptions.EQ),
            };
            QueryResponse lobbies = await LobbyService.Instance.QueryLobbiesAsync(options);

            foreach (Transform child in lobbyItemParent)
            {
                Destroy(child.gameObject);
            }

            foreach (Lobby lobby in lobbies.Results)
            {
                LobbyItem lobbyItem = Instantiate(lobbyItemPrefab, lobbyItemParent);
                lobbyItem.SetItem(this, lobby);
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.LogException(e);
        }

        isRefreshing = false;
    }
    public async void JoinByLobbyIdAsync(string lobbyJoinCode)
    {
        await ClientSingleton.Instance.JoinByLobbyIdAsync(lobbyJoinCode);
        LobbyManager.Instance.EnterRoom(false);
    }
}

using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Core;
using Unity.Services.Relay.Models;
using Unity.Services.Relay;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Collections.Generic;
using Unity.Services.Authentication;

public class ClientSingleton : MonoBehaviour
{
    #region 싱글톤 처리
    static ClientSingleton instance;
    public static ClientSingleton Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject singletonObject = new GameObject("ClientSingleton");
                instance = singletonObject.AddComponent<ClientSingleton>();
                DontDestroyOnLoad(singletonObject);
            }
            return instance;
        }
    }
    #endregion

    JoinAllocation allocation;
    public Lobby lobby;

    public Task<ILobbyEvents> lobbyEvents;

    public void AddLobbyCallbackEvents(Lobby lobby)
    {
        this.lobby = lobby;

        //  로비 콜백함수들 추가
        LobbyEventCallbacks callbacks = new LobbyEventCallbacks();
        callbacks.LobbyChanged += OnLobbyChanged;
        callbacks.KickedFromLobby += OnKickedFromLobby;
        callbacks.LobbyEventConnectionStateChanged += OnLobbyEventConnectionStateChanged;

        lobbyEvents = LobbyService.Instance.SubscribeToLobbyEventsAsync(lobby.Id, callbacks);
    }
    private void OnLobbyEventConnectionStateChanged(LobbyEventConnectionState state)
    {
        Debug.Log("로비이벤트커넥션어쩌구 " + state);
        switch (state)
        {
            case LobbyEventConnectionState.Subscribed:
                LobbyManager.Instance.playerList.UpdatePlayerList(lobby.Id);
                break;
        }
    }

    private void OnKickedFromLobby()
    {
        lobbyEvents = null;
        Debug.Log("로비킥드 ㅋ");
        if (NetworkManager.Singleton.IsHost)
        {
            HostSingleton.Instance.StopAllCoroutines();
        }
        NetworkManager.Singleton.Shutdown();
        LobbyManager.Instance.ExitRoom();
    }

    private void OnLobbyChanged(ILobbyChanges changes)
    {
        Debug.Log($"LobbyChanged 이벤트 발생! changes 정보: {JsonUtility.ToJson(changes)}");
        if (changes.LobbyDeleted)
        {
            //  로비가 삭제되면 자동으로 로비에서 킥 해주기 때문에 필요 없음.
            //NetworkManager.Singleton.Shutdown();
        }
        else 
        {
            changes.ApplyToLobby(lobby);

            //  로비 씬이 아닐 때는 Update를 하지 않도록 함.
            //  게임 시작 들어갈 때는 로비 씬이 아니도록 바꾸고, 로비를 비공개로 바꿀 때 불릴 것 같아서?
            //  시작하면 로비를 부숴도 될 듯
            if (LobbyManager.Instance != null)
            {
                LobbyManager.Instance.playerList.UpdatePlayerList(lobby.Id);
            }
        }
        // Refresh the UI in some way
    }

    public async Task<bool> InitAsync()
    {
        await UnityServices.InitializeAsync();

        AuthState state = await Authenticator.DoAuth();

        if (state == AuthState.Authenticated)
        {
            return true;
        }

        return false;
    }

    //  릴레이 서비스 이용해서 allocation에 들어가기
    public async Task<bool> StartClientByLobbyCodeAsync(string lobbyJoinCode)
    {
        Debug.Log("클라이언트에서 LobbyCode로 Join Lobby시도, lobbyJoinCode: " + lobbyJoinCode);
        string allocationJoinCode = "";
        await LobbyManager.Instance.PerformWithLoading(async () =>
        {
            try
            {
                JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions()
                {
                    Player = new Player(
                        id: AuthenticationService.Instance.PlayerId,
                        data: new Dictionary<string, PlayerDataObject>
                        {
                            { "PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, AuthenticationService.Instance.PlayerName) }
                        }
                    )
                };
                lobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyJoinCode, options);

                if (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsConnectedClient)
                {
                    NetworkManager.Singleton.Shutdown();
                }

                allocationJoinCode = lobby.Data["allocationJoinCode"].Value;
                Debug.Log("allocationJoinCode: " + allocationJoinCode);

                allocation = await RelayService.Instance.JoinAllocationAsync(allocationJoinCode);

                AddLobbyCallbackEvents(lobby);

                UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                RelayServerData relayServerData = allocation.ToRelayServerData("dtls");
                transport.SetRelayServerData(relayServerData);
                NetworkManager.Singleton.StartClient();
                Debug.Log("StartClientAsync");
            }
            catch (LobbyServiceException e)
            {
                Debug.Log("로비 조인 에러" + e);
                throw;
            }
            catch (RelayServiceException e)
            {
                Debug.Log("Relay로 allocation 에러" + e);
                throw;
            }
            catch
            {
                Debug.Log("클라이언트 접속 아무튼 에러");
                throw;
            }
        });
        return true;
    }

    public async Task<bool> JoinByLobbyIdAsync(string lobbyId)
    {
        Debug.Log("클라이언트에서 lobbyId Join Lobby시도, lobbyId: " + lobbyId);
        string allocationJoinCode = "";
        await LobbyManager.Instance.PerformWithLoading(async () =>
        {
            try
            {
                JoinLobbyByIdOptions options = new JoinLobbyByIdOptions()
                {
                    Player = new Player(
                        id: AuthenticationService.Instance.PlayerId,
                        data: new Dictionary<string, PlayerDataObject>
                        {
                            { "PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, AuthenticationService.Instance.PlayerName) }
                        }
                    )
                }; 
                lobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyId, options);

                allocationJoinCode = lobby.Data["allocationJoinCode"].Value;
                Debug.Log("allocationJoinCode: " + allocationJoinCode);

                if (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsConnectedClient)
                {
                    NetworkManager.Singleton.Shutdown();
                }

                allocation = await RelayService.Instance.JoinAllocationAsync(allocationJoinCode);

                AddLobbyCallbackEvents(lobby);

                UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                RelayServerData relayServerData = allocation.ToRelayServerData("dtls");
                transport.SetRelayServerData(relayServerData);
                NetworkManager.Singleton.StartClient();
                Debug.Log("StartClientAsync");
            }
            catch (LobbyServiceException e)
            {
                Debug.Log("로비 조인 에러" + e);
                throw;
            }
            catch (RelayServiceException e)
            {
                Debug.Log("Relay로 allocation 에러" + e);
                throw;
            }
            catch
            {
                Debug.Log("클라이언트 접속 아무튼 에러");
                throw;
            }
        });
        return true;
    }
}

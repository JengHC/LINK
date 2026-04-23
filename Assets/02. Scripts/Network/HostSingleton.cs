using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Lobbies.Models;
using Unity.Services.Lobbies;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using System.Collections;
using System.Text;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;

public class HostSingleton : MonoBehaviour
{
    #region 싱글톤 처리
    static HostSingleton instance;
    public static HostSingleton Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject singletonObject = new GameObject("HostSingleton");
                instance = singletonObject.AddComponent<HostSingleton>();
                DontDestroyOnLoad(singletonObject);
            }
            return instance;
        }
    }
    #endregion

    int MaxConnections = 5;
    public Allocation allocation;
    string allocationJoinCode;
    string lobbyJoinCode;
    public string lobbyId;
    Lobby lobby;
    float heartbeatLobbyDelay = 15f;

    public Task<ILobbyEvents> lobbyEvents;

    public async Task<string> StartHostAsync()
    {
        #region CreateAllocation
        //  릴레이 접속 후, Join 코드 받아오기.
        try
        {
            allocation = await RelayService.Instance.CreateAllocationAsync(MaxConnections);
            allocationJoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            Debug.Log("allocationJoinCode: " + allocationJoinCode);
        }
        catch (RelayServiceException e)
        {
            Debug.LogException(e);
            throw e;
        }
        #endregion

        #region CreateLobby 
        //위에서 얻은 릴레이 서비스의 조인 코드가지고 로비 서비스를 이용해 로비 만들기
        try
        {
            //  로비 옵션.
            CreateLobbyOptions options = new CreateLobbyOptions()
            {
                IsPrivate = false,
                Player = new Player(
                    id: AuthenticationService.Instance.PlayerId,
                    data: new Dictionary<string, PlayerDataObject>
                    {
                        { "PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, AuthenticationService.Instance.PlayerName) }
                    }
                ),
                Data = new Dictionary<string, DataObject>
                {
                    {
                        "allocationJoinCode",
                        new DataObject(DataObject.VisibilityOptions.Member, allocationJoinCode)
                    }
                }
            };

            string hostName = AuthenticationService.Instance.PlayerName;
            lobby = await LobbyService.Instance.CreateLobbyAsync(hostName + "의 방", MaxConnections, options);
            lobbyJoinCode = lobby.LobbyCode;
            lobbyId = lobby.Id;
            Debug.Log("lobbyId: " + lobbyId);
            Debug.Log("LobbyCode: " + lobbyJoinCode);

            ClientSingleton.Instance.AddLobbyCallbackEvents(lobby);

            StartCoroutine(HeartBeatLobby());
        }
        catch (LobbyServiceException e)
        {
            Debug.LogException(e);
            throw e;
        }
        #endregion

        UnityTransport transport = NetworkManager.Singleton.gameObject.GetComponent<UnityTransport>();
        RelayServerData relayServerData = allocation.ToRelayServerData("dtls");
        transport.SetRelayServerData(relayServerData);

        //NetworkManager.Singleton.StartHost();

        Debug.Log("StartHostAsyncSuccess");
        return lobbyJoinCode;
    }

    IEnumerator HeartBeatLobby()
    {
        var delay = new WaitForSecondsRealtime(heartbeatLobbyDelay);

        while (true)
        {
            LobbyService.Instance.SendHeartbeatPingAsync(lobbyId);
            yield return delay;
        }
    }
}

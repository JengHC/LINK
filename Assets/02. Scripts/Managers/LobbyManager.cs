using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WebSocketSharp;

public class LobbyManager : MonoBehaviour
{
    #region 싱글톤 처리
    private static LobbyManager instance;

    public static LobbyManager Instance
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

    [SerializeField] TextMeshProUGUI joinCodeTmp;
    [SerializeField] TMP_InputField joinCodeField;
    [SerializeField] TMP_InputField userNameField;

    [SerializeField] Button changeNameButton;
    [SerializeField] Button hostButton;
    [SerializeField] Button joinButton;
    [SerializeField] Button leaveSessionButton;
    [SerializeField] Button deleteLobbyButton;
    [SerializeField] Button startGameButton;

    [SerializeField] GameObject LobbiesPanel;
    [SerializeField] GameObject RoomPanel;

    public LobbyList lobbyList;
    public PlayerList playerList;

    async void Start()
    {
        await PerformWithLoading(async () =>
        {
            //  로그인이 될 때까지 1초씩 10번 기다림. 10초동안 로그인 못하면.. 에러날듯.
            for (int i = 0; i < 10; ++i)
            {
                if (Authenticator.state == AuthState.Authenticated)
                {
                    break;
                }
                await Task.Delay(1000);
            }
            string userName = AuthenticationService.Instance.PlayerName;
            if (userName.Contains("#"))
            {
                userName = userName.Substring(0, userName.LastIndexOf("#"));
            }

            userNameField.text = userName;
        });
        ExitRoom();
    }
    public async void ChangeName()
    {
        if (userNameField.text.Length > 10)
        {
            Debug.Log("이름이 너무 길어요 경고창");
            return;
        }
        if (userNameField.text.IsNullOrEmpty())
        {
            Debug.Log("빈칸이래요 ㅋ");
        }
        await PerformWithLoading(async () =>
        {
            await AuthenticationService.Instance.UpdatePlayerNameAsync(userNameField.text);
        });
    }
    public async void StartHost()
    {
        Debug.Log("StartHost눌림");
        await PerformWithLoading(async () =>
        {
            string joinCode = await HostSingleton.Instance.StartHostAsync();
            Debug.Log("StartHostAsynct성공");

            joinCodeTmp.text = joinCode;
            EnterRoom(true);
        });
    }
    public void CopyCode()
    {
        GUIUtility.systemCopyBuffer = joinCodeTmp.text;
    }
    public async void StartClient()
    {
        await PerformWithLoading(async () =>
        {
            if (await ClientSingleton.Instance.StartClientByLobbyCodeAsync(joinCodeField.text))
            {
                EnterRoom(false);
            }
        });
    }

    public async void LeaveSessionPressed()
    {
        await PerformWithLoading(async () =>
        {
            try
            {
                await LobbyService.Instance.RemovePlayerAsync(
                    ClientSingleton.Instance.lobby.Id,
                    AuthenticationService.Instance.PlayerId);
                NetworkManager.Singleton.Shutdown();
                ExitRoom();
            }
            catch (Exception e)
            {
                Debug.Log(e);
                throw;
            }
        });
    }
    public async void DeleteLobbyPressed()
    {
        await PerformWithLoading(async () =>
        {
            try
            {
                await LobbyService.Instance.DeleteLobbyAsync(
                    HostSingleton.Instance.lobbyId);
                NetworkManager.Singleton.Shutdown();
                
                ExitRoom();
            }
            catch (Exception e)
            {
                Debug.Log(e);
                throw;
            }
        });
    }

    public async Task PerformWithLoading (Func<Task> functionToPerform)
    {
        UIManager.Instance.ActiveLoadingCanvas();
        try
        {
            await functionToPerform();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            UIManager.Instance.DeactiveLoadingCanvas();
        }
    }

    public async void StartGamePressed()
    {
        Allocation allocation = HostSingleton.Instance.allocation;

        UnityTransport transport = NetworkManager.Singleton.gameObject.GetComponent<UnityTransport>();
        RelayServerData relayServerData = allocation.ToRelayServerData("dtls");
        transport.SetRelayServerData(relayServerData);

        await SetLobbyPrivate();

        StartCoroutine(StartHostCoroutine());
        //NetworkManager.Singleton.SceneManager.LoadScene("BlockPathGame", LoadSceneMode.Single);
        //NetworkManager.Singleton.SceneManager.LoadScene("BulletPartyGame", LoadSceneMode.Single);
        //NetworkManager.Singleton.SceneManager.LoadScene("CrossGame", LoadSceneMode.Single);
        //NetworkManager.Singleton.SceneManager.LoadScene("AvoidBombGame", LoadSceneMode.Single);
        //NetworkManager.Singleton.SceneManager.LoadScene("ReflectionGame", LoadSceneMode.Single);
    }

    IEnumerator StartHostCoroutine()
    {
        NetworkManager.Singleton.StartHost();
        yield return new WaitForSeconds(4f);
        GameSelectManager.Instance.ShowFirstSelectType();
    }

    public void LobbyListRefreshPressed()
    {
        lobbyList.RefreshLobbyItemList();
    }

    public void EnterRoom(bool isHost)
    {
        LobbiesPanel.SetActive(false);
        RoomPanel.SetActive(true);
        HostingHandleButtons(isHost);
    }

    public void ExitRoom()
    {
        LobbiesPanel.SetActive(true);
        RoomPanel.SetActive(false);
        StopHostingHandleButtons();
        lobbyList.RefreshLobbyItemList();
    }
    private async Task SetLobbyPrivate()
    {
        UpdateLobbyOptions options = new UpdateLobbyOptions()
        {
            IsPrivate = true,
            IsLocked = true
        };
        await LobbyService.Instance.UpdateLobbyAsync(HostSingleton.Instance.lobbyId, options);
    }

    void HostingHandleButtons(bool isHost)
    {
        changeNameButton.interactable = false;
        hostButton.interactable = false;
        joinButton.interactable = false;
        leaveSessionButton.gameObject.SetActive(!isHost);
        deleteLobbyButton.gameObject.SetActive(isHost);
        startGameButton.interactable = isHost;
    }
    void StopHostingHandleButtons()
    {
        changeNameButton.interactable = true;
        hostButton.interactable = true;
        joinButton.interactable = true;
        startGameButton.interactable = false;
    }

    public void TestPressed()
    {
    }
}

using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI onwerNameTmp;
    [SerializeField] TextMeshProUGUI lobbyPlayersTmp;

    LobbyList lobbyList;
    string lobbyId;

    public void SetItem(LobbyList lobbyList, Lobby lobby)
    {
        onwerNameTmp.text = lobby.Name;
        foreach (Player player in lobby.Players)
        {
            Debug.Log(player.Data["PlayerName"].Value);
        }
        
        lobbyPlayersTmp.text = lobby.Players.Count + " / " + lobby.MaxPlayers;
        lobbyId = lobby.Id;
        this.lobbyList = lobbyList;
    }

    public void JoinPressed()
    {
        lobbyList.JoinByLobbyIdAsync(lobbyId);
    }
}

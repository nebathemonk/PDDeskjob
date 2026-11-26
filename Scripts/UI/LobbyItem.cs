using TMPro;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;

public class LobbyItem : MonoBehaviour
{
    [SerializeField] TMP_Text lobbyNameText;
    [SerializeField] TMP_Text lobbyPlayersText;

    private LobbyList lobbyList;
    private Lobby lobby;

    public void Initialize(LobbyList list, Lobby lobby)
    {
        lobbyNameText.text = lobby.Name;
        lobbyPlayersText.text = $"{lobby.Players.Count}/{lobby.MaxPlayers}";
        lobbyList = list;
        this.lobby = lobby;
    }

    public void JoinButtonHit()
    {
        lobbyList.JoinAsync(lobby);
    }
}

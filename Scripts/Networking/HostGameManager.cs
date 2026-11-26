using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostGameManager : IDisposable
{
    private const int MaxConnections = 20;
    private const string ConnectionType = "dtls";
    private const string GameSceneName = "Game";
    private Allocation allocation;
    private string joinCode;
    private string lobbyId;
    public NetworkServer NetworkServer { get; private set; }

    public async Task StartHostAsync(int totalPlayers, string sceneName)
    {
        try
        {
            allocation = await RelayService.Instance.CreateAllocationAsync(totalPlayers);
        }
        catch(Exception e)
        {
            Debug.Log(e);
        }

        try
        {
            joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            Debug.Log(joinCode);
        }
        catch (Exception e) { Debug.LogError(e); return; }

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation, ConnectionType);
        transport.SetRelayServerData(relayServerData);
        //LOBBY Creation
        try
        {
            CreateLobbyOptions LobbyOptions = new CreateLobbyOptions();
            LobbyOptions.IsPrivate = false;
            LobbyOptions.Data = new Dictionary<string, DataObject>()
            {
                {
                    "JoinCode",new DataObject(visibility:DataObject.VisibilityOptions.Public,value:joinCode)
                }
            };
            string playerName=PlayerPrefs.GetString(NameSelector.PlayerNameKey, "Player");
            Lobby lobby= await LobbyService.Instance.CreateLobbyAsync($"{playerName}'s Lobby", totalPlayers, LobbyOptions);
            lobbyId = lobby.Id;
            HostSingleton.Instance.StartCoroutine(HeartbeatLobby(15));
        }
        catch(LobbyServiceException e)
        {
            Debug.LogError(e);
            return;
        }

        //Host Start
        NetworkServer = new NetworkServer(NetworkManager.Singleton);

        UserData userData = new UserData()
        {
            userName = PlayerPrefs.GetString(NameSelector.PlayerNameKey, "NoName"),
            userAuthId = AuthenticationService.Instance.PlayerId
        };
        //serialize the user data and send to server
        string payload = JsonUtility.ToJson(userData);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payloadBytes;

        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
    private System.Collections.IEnumerator HeartbeatLobby(float waitTimeSeconds)
    {
        WaitForSecondsRealtime delay = new WaitForSecondsRealtime(waitTimeSeconds);
        while (true)
        {
            LobbyService.Instance.SendHeartbeatPingAsync(lobbyId);
            yield return delay;
        }
    }

    public async void Dispose()
    {
        HostSingleton.Instance.StopCoroutine(nameof(HeartbeatLobby));
        if (!string.IsNullOrEmpty(lobbyId))
        {
            try
            {
                await LobbyService.Instance.DeleteLobbyAsync(lobbyId);
            }
            catch(LobbyServiceException e)
            {
                Debug.LogException(e);
            }
            lobbyId=string.Empty;
        }
       NetworkServer?.Dispose();
    }

}

using System;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ClientGameManager : IDisposable
{
    private const string MenuSceneName = "Menu";
    private JoinAllocation allocation;
    private const string ConnectionType = "dtls";
    //private const string GameSceneName = "Game";
    private NetworkClient networkClient;
    public async Task<bool> InitAsync()
    {
        //authenticate player
        await UnityServices.InitializeAsync();
        NetworkClient networkClient = new NetworkClient(NetworkManager.Singleton);
        AuthState authState = await AuthenticationWrapper.DoAuth();
        if(authState==AuthState.Authenticated)
        {
            return true;
        }
        return false;
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(MenuSceneName);
    }

    public async Task StartClientAsync(string joinCode)
    {
        try
        {
            allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
        }
        catch (Exception e)
        {
            Debug.Log(e);
            return;
        }

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation, ConnectionType);
        transport.SetRelayServerData(relayServerData);

        UserData userData = new UserData()
        {
            userName=PlayerPrefs.GetString(NameSelector.PlayerNameKey,"NoName"),
            userAuthId= AuthenticationService.Instance.PlayerId
        };
        //serialize the user data and send to server
        string payload=JsonUtility.ToJson(userData);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payloadBytes;

        NetworkManager.Singleton.StartClient();

    }

    public void Dispose()
    {
        networkClient?.Dispose();
    }
}

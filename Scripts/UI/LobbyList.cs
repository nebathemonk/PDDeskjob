using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LobbyList : MonoBehaviour
{
    [SerializeField] LobbyItem lobbyPrefab;
    [SerializeField] Transform lobbyItemParent;
    private bool isJoining;
    private bool isRefreshing;

    private void OnEnable()
    {
        RefreshList();
    }
    public async void JoinAsync(Lobby lobby)
    {
        if (isJoining) { return; }
        isJoining = true;
        try
        {
           Lobby lobbyToJoin = await LobbyService.Instance.JoinLobbyByIdAsync(lobby.Id);
            string joinCode = lobbyToJoin.Data["JoinCode"].Value;
            await ClientSingleton.Instance.gameManager.StartClientAsync(joinCode);
        }
        catch(LobbyServiceException ex) 
        {
            Debug.LogError(ex);
        }
        isJoining=false;
    }

    public async void RefreshList()
    {
        if(isRefreshing) { return; }
        isRefreshing = true;

        try
        {
            QueryLobbiesOptions options = new QueryLobbiesOptions();
            options.Count = 25;
            options.Filters = new List<QueryFilter>()
        {
            new QueryFilter(
                field:QueryFilter.FieldOptions.AvailableSlots,op:QueryFilter.OpOptions.GT,value:"0"),
            new QueryFilter(
                field:QueryFilter.FieldOptions.IsLocked,op:QueryFilter.OpOptions.EQ,value:"0")

        };
            QueryResponse lobbies= await LobbyService.Instance.QueryLobbiesAsync(options);

            foreach(Transform child in lobbyItemParent)
            {
                Destroy(child.gameObject);
            }
            foreach(Lobby lobby in lobbies.Results)
            {
                LobbyItem lobbyItem = Instantiate(lobbyPrefab, lobbyItemParent);
                lobbyItem.Initialize(this, lobby);
            }
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogError(ex); 
        }


        isRefreshing = false;
    }
}

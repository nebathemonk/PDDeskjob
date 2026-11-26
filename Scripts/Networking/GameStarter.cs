using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Lobby scene. Only the host sees/uses the Start button.</summary>
public class GameStarter : MonoBehaviour
{
    [SerializeField] Button startButton;
    [SerializeField] string gameSceneName = "Desk"; // must be in Build Settings

    DepartmentSelection selection;

    void Start()
    {
        selection = DepartmentSelection.Instance;
        if (selection != null) selection.OnSelectionChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (selection != null) selection.OnSelectionChanged -= Refresh;
    }

    void Update()
    {
        // Players joining/leaving doesn't change the list, so re-check cheaply.
        Refresh();
    }

    void Refresh()
    {
        var nm = NetworkManager.Singleton;
        bool isHost = nm != null && nm.IsServer;
        startButton.gameObject.SetActive(isHost);
        if (!isHost) return;

        selection = selection != null ? selection : DepartmentSelection.Instance;
        startButton.interactable = selection != null && selection.EveryoneHasClaim();
    }

    public void OnStartClicked()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer) return;
        if (selection == null || !selection.EveryoneHasClaim()) return;

        PlayerAssignments.Clear();

        // 1) Everyone's chosen department
        var departments = (DepartmentType[])System.Enum.GetValues(typeof(DepartmentType));
        foreach (var d in departments)
        {
            ulong owner = selection.GetOwner(d);
            if (owner != DepartmentSelection.Unclaimed) PlayerAssignments.Add(owner, d);
        }

        // 2) With fewer than 4 players, leftover departments are handed out round-robin
        var clients = new List<ulong>(nm.ConnectedClientsIds);
        int next = 0;
        foreach (var d in departments)
        {
            if (selection.GetOwner(d) != DepartmentSelection.Unclaimed) continue;
            PlayerAssignments.Add(clients[next % clients.Count], d);
            next++;
        }

        // TODO: lock the Unity Lobby here so nobody joins mid-game:
        // LobbyService.Instance.UpdateLobbyAsync(lobbyId, new UpdateLobbyOptions { IsLocked = true });

        nm.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
    }
}

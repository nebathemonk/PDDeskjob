using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Place on an in-scene NetworkObject in the DESK scene.
/// Once every client has finished loading, the host spawns one Department per assignment,
/// owned by the client that picked it.
/// </summary>
public class DepartmentSpawner : NetworkBehaviour
{
    // Index must match the DepartmentType enum: Accounting, Logistics, Research, Outreach.
    // Each prefab needs a NetworkObject + Department (with its matching Type set) and must be
    // registered in the NetworkManager's prefab list.
    [SerializeField] NetworkObject[] departmentPrefabs;

    bool spawned;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null && NetworkManager.SceneManager != null)
            NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
    }

    void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
                              List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (spawned || sceneName != gameObject.scene.name) return;
        spawned = true;

        foreach (var pair in PlayerAssignments.All)
        {
            // Skip anyone who disconnected during loading
            if (!NetworkManager.ConnectedClientsIds.Contains(pair.Key)) continue;

            foreach (DepartmentType type in pair.Value)
            {
                var prefab = departmentPrefabs[(int)type];
                NetworkObject obj = Instantiate(prefab);
                obj.SpawnWithOwnership(pair.Key, destroyWithScene: true);
            }
        }
    }
}

using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Place on an in-scene NetworkObject in the LOBBY scene.
/// The host owns the truth: clients only ask, the host accepts or ignores.
/// Because the host handles RPCs one at a time, two players can never end up
/// with the same department, even if they click in the same frame.
/// </summary>
public class DepartmentSelection : NetworkBehaviour
{
    public static DepartmentSelection Instance { get; private set; }

    public const ulong Unclaimed = ulong.MaxValue;
    const int DepartmentCount = 4;

    // index = (int)DepartmentType, value = clientId that owns it (or Unclaimed)
    NetworkList<ulong> owners;

    // NOTE: fully qualified because the project has its own global class named Action.
    public event System.Action OnSelectionChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        owners = new NetworkList<ulong>();
    }

    public override void OnNetworkSpawn()
    {
        owners.OnListChanged += HandleListChanged;

        if (IsServer)
        {
            owners.Clear();
            for (int i = 0; i < DepartmentCount; i++) owners.Add(Unclaimed);
            NetworkManager.OnClientDisconnectCallback += ReleaseAllFor;
        }
        OnSelectionChanged?.Invoke();
    }

    public override void OnNetworkDespawn()
    {
        owners.OnListChanged -= HandleListChanged;
        if (IsServer && NetworkManager != null)
            NetworkManager.OnClientDisconnectCallback -= ReleaseAllFor;
    }

    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    void HandleListChanged(NetworkListEvent<ulong> e) => OnSelectionChanged?.Invoke();

    // ---------- Client-facing API ----------

    /// <summary>Click once to claim, click your own department again to release it.</summary>
    public void RequestToggle(DepartmentType dept) => ToggleClaimRpc(dept);

    [Rpc(SendTo.Server)]
    void ToggleClaimRpc(DepartmentType dept, RpcParams rpcParams = default)
    {
        ulong sender = rpcParams.Receive.SenderClientId;
        int i = (int)dept;

        if (owners[i] == sender)            // already mine -> release
        {
            owners[i] = Unclaimed;
            return;
        }
        if (owners[i] != Unclaimed) return; // someone else has it -> reject

        ReleaseAllFor(sender);              // one pick per player: drop previous pick
        owners[i] = sender;
    }

    void ReleaseAllFor(ulong clientId)
    {
        if (!IsServer) return;
        for (int i = 0; i < owners.Count; i++)
            if (owners[i] == clientId) owners[i] = Unclaimed;
    }

    // ---------- Queries (work on every machine) ----------

    public ulong GetOwner(DepartmentType dept) => owners[(int)dept];

    public bool IsReady => IsSpawned && owners.Count == DepartmentCount;

    public bool HasClaim(ulong clientId)
    {
        for (int i = 0; i < owners.Count; i++)
            if (owners[i] == clientId) return true;
        return false;
    }

    public bool EveryoneHasClaim()
    {
        if (!IsReady) return false;
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
            if (!HasClaim(id)) return false;
        return true;
    }
}

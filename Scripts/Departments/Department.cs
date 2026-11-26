using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// One per department, spawned by the host with ownership given to the player who controls it.
/// Funds/manpower are NetworkVariables: only the host writes, everyone reads.
/// </summary>
public class Department : NetworkBehaviour
{
    // ---- Local-machine registries (rebuilt every session) ----
    public static readonly List<Department> All = new();    // every department in the game
    public static readonly List<Department> Owned = new();  // the ones THIS machine controls
    public static Department Current { get; private set; }  // the one whose actions the UI is showing

    // System.Action fully qualified: the project has its own global class named Action.
    public static event System.Action<Department> OnOwnedDepartmentAdded;
    public static event System.Action<Department> OnCurrentChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        All.Clear(); Owned.Clear(); Current = null;
        OnOwnedDepartmentAdded = null; OnCurrentChanged = null;
    }

    [SerializeField] DepartmentType type;
    [SerializeField] string displayName;

    readonly NetworkVariable<int> funds = new();
    readonly NetworkVariable<int> manpower = new();

    List<Action> actionList; // Action = the project's own abstract class
    Action currentAction;

    public event EventHandler OnResourceChange;

    public DepartmentType Type => type;

    void Awake()
    {
        actionList = new List<Action>();
        GetComponents<Action>(actionList);
        foreach (Action a in actionList) a.SetDepartment(this);
    }

    public override void OnNetworkSpawn()
    {
        All.Add(this);
        funds.OnValueChanged += HandleResourceChanged;
        manpower.OnValueChanged += HandleResourceChanged;

        if (IsOwner)
        {
            Owned.Add(this);
            MapGridObject.NodeClicked += MapGridObject_NodeClicked;
            OnOwnedDepartmentAdded?.Invoke(this);
            if (Current == null) SetCurrent(this);
        }
    }

    public override void OnNetworkDespawn()
    {
        All.Remove(this);
        Owned.Remove(this);
        funds.OnValueChanged -= HandleResourceChanged;
        manpower.OnValueChanged -= HandleResourceChanged;
        MapGridObject.NodeClicked -= MapGridObject_NodeClicked;
        if (Current == this) Current = null;
    }

    void HandleResourceChanged(int previous, int current)
    {
        OnResourceChange?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Call from your department tab UI (or automatically when you only own one).</summary>
    public static void SetCurrent(Department dept)
    {
        Current = dept;
        if (dept != null && ResourceManager.Instance != null)
            ResourceManager.Instance.PopulateActionMenu(dept);
        OnCurrentChanged?.Invoke(dept);
    }

    void MapGridObject_NodeClicked(MapGridObject node)
    {
        if (Current != this) return; // only the department being viewed reacts to clicks
        currentAction?.NodeClicked(node);
    }

    public void SetCurrentAction(Action action) { currentAction = action; }
    public Action[] GetActionList() { return actionList.ToArray(); }
    public int GetFunds() { return funds.Value; }
    public int GetManpower() { return manpower.Value; }

    // Host-only writes. Clients must go through an RPC (next step) so the host validates.
    public void ChangeFunds(int change)
    {
        if (!IsServer) { Debug.LogWarning("ChangeFunds called on a client - ignored."); return; }
        funds.Value = Mathf.Max(0, funds.Value + change);
    }

    public void ChangeManpower(int change)
    {
        if (!IsServer) { Debug.LogWarning("ChangeManpower called on a client - ignored."); return; }
        manpower.Value = Mathf.Max(0, manpower.Value + change);
    }

    public override string ToString() => string.IsNullOrEmpty(displayName) ? type.ToString() : displayName;
}

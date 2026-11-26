using NGOStarterPack;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

public class Department : NetworkBehaviour
{
    int funds;
    int manpower;
    List<Action> actionList;
    [SerializeField] string displayName;
    Action currentAction;
    ulong OwnerClientID;

    public event EventHandler OnResourceChange;

    private void Awake()
    {
        actionList=new List<Action>();
        GetComponents<Action>(actionList);
        foreach(Action a in actionList) { a.SetDepartment(this); }
    }

    private void Start()
    {
        MapGridObject.NodeClicked += MapGridObject_NodeClicked;
    }
    private void OnDisable()
    {
        MapGridObject.NodeClicked -= MapGridObject_NodeClicked;
    }

    public void SetOwnerClientID(ulong ownerClientID) { OwnerClientID= ownerClientID; }
    public ulong GetOwnerClientID() { return OwnerClientID; }

    private void MapGridObject_NodeClicked(MapGridObject @object)
    {
        currentAction?.NodeClicked(@object);
    }

    public void SetCurrentAction(Action action) { currentAction = action; }
    public Action[] GetActionList() { return actionList.ToArray(); }
    public int GetFunds() { return funds; }
    public int GetManpower() { return manpower; }

    public override string ToString()
    {
        return displayName;
    }

    public void ChangeFunds(int change)
    {
        if (funds + change >= 0) { funds += change; }
        else { funds = 0; }
        OnResourceChange?.Invoke(this, EventArgs.Empty);
    }
    public void ChangeManpower(int change)
    {
        if (manpower + change >= 0) { manpower += change; }
        else { manpower = 0; }
        OnResourceChange?.Invoke(this, EventArgs.Empty);
    }

}

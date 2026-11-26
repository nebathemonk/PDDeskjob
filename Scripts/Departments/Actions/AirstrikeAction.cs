using UnityEngine;
using System;
using System.Runtime.CompilerServices;

public class AirstrikeAction : Action
{
    private void Awake()
    {
        fundCost=0;
        manpowerCost=0;
        displayName="Airstrike";
        turnCost=1;
    }
    public override void NodeClicked(MapGridObject nodeClicked)
    {
        Debug.Log("Air Strike target selected!");
        base.PerformAction();
    }
}

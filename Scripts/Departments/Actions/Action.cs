using System;
using UnityEngine;

public abstract class Action : MonoBehaviour
{
    [SerializeField] protected int fundCost;
    [SerializeField] protected int manpowerCost;
    [SerializeField] protected string displayName;
    [SerializeField] protected int turnCost;
    protected Department department;

    private void Start()
    {
        //RequestManager.Instance.OnRequestChanged += OrderManager_OnOrderChanged;
    }

    private void OrderManager_OnOrderChanged(object sender, EventArgs e)
    {
        ResourceManager.Instance.UpdateResources();
    }

    public virtual void NodeClicked(MapGridObject nodeClicked)
    {
        Debug.Log(displayName + " was used on " + nodeClicked.ToString());
    }

    public virtual void ActionSelected()
    {
        if (CanPerformAction())
        {
            department.SetCurrentAction(this);
        }
    }

    public void SetDepartment(Department department) { this.department= department; }

    public virtual bool CanPerformAction()
    {
        if (!ResourceManager.Instance.TryChangeDeptFunds(department, -fundCost))
        {
            return false; //no money
        }
        if (!ResourceManager.Instance.TryChangeDeptManpower(department, -manpowerCost))
        {
            return false; //no mans
        }
        return true; //we could do this action if we want
    }
    public virtual bool PerformAction()
    {
        if (ResourceManager.Instance.TryChangeDeptFunds(department, -fundCost))
        {
            ResourceManager.Instance.ChangeDeptFunds(department, -fundCost);
        }
        else { return false; }
        if (ResourceManager.Instance.TryChangeDeptManpower(department, -manpowerCost))
        {
            ResourceManager.Instance.ChangeDeptManpower(department, -manpowerCost);
        }
        else { return false; }
        department.SetCurrentAction(null);
        return true;
    }

    public int GetTurnCost() { return  turnCost; }
    public int GetFundCost() { return fundCost; }
    public int GetManpowerCost() { return manpowerCost; }
    public string GetDisplayName() { return displayName; }
}

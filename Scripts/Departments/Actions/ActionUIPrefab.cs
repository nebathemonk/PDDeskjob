using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

[RequireComponent(typeof(UIShaker))]
public class ActionUIPrefab : NetworkBehaviour
{
    [SerializeField] TextMeshProUGUI NameText;
    [SerializeField] TextMeshProUGUI FundText;
    [SerializeField] TextMeshProUGUI ManpowerText;
    [SerializeField] TextMeshProUGUI TurnsText;
    Action action;
    public void Setup(Action action)
    {
        this.action = action;
        NameText.text = action.GetDisplayName();
        FundText.text = "Funds: "+action.GetFundCost().ToString();
        ManpowerText.text = "Manpower: "+action.GetManpowerCost().ToString();
        TurnsText.text = "Turns: "+action.GetTurnCost().ToString();
    }

    public void OrderButtonPressed()
    {
        if (!IsOwner) { return; }
        
        //need to do some validation and what not
        if (action.CanPerformAction())
        {
            action.ActionSelected();
        } 
        else
        {
            //did not have the resources necessary
            GetComponent<UIShaker>().TriggerShake();
        }

    }

}

using UnityEngine;

public class SpendFundsAction : Action
{
    private void Awake()
    {
        fundCost = 10;
        manpowerCost = 0;
        displayName = "SpendFunds";
        turnCost = 1;
    }
}

using NUnit.Framework;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ResourceManager : NetworkBehaviour
{
    public static ResourceManager Instance;

    [SerializeField] int totalFunds;
    [SerializeField] int totalManpower;
    [SerializeField] TextMeshProUGUI totalFundsText;
    [SerializeField] TextMeshProUGUI totalManpowerText;
    [SerializeField] TextMeshProUGUI deptFundsText;
    [SerializeField] TextMeshProUGUI deptManpowerText;
    public Transform actionCardPrefab;
    public Transform actionCardHolder;
    [SerializeField] MapGridObject homeBaseNode;

    private void Awake()
    {
        if (Instance != null) { Destroy(this.gameObject); }
        Instance = this;
    }

    private void Start()
    {
        RequestManager.Instance.OnRequestChanged += OrderManager_OnOrderChanged;
        UpdateResources();
    }


    public void PopulateActionMenu(Department department)
    {
        foreach (Transform t in actionCardHolder) { Destroy(t.gameObject); } //clear the old action list
        Action[] actionList = department.GetActionList();
        foreach (Action a in actionList)
        {
            ActionUIPrefab newAction = Instantiate(actionCardPrefab, actionCardHolder).GetComponent<ActionUIPrefab>();
            newAction.Setup(a);
            //make a new action card and set its action
        }
    }
    public bool TryChangeTotalFunds(int change)
    {
        int newFunds = totalFunds + change;
        if(newFunds < 0) { return false; }
        return true;
    }

    public bool TryChangeTotalManpower(int change)
    {
        int newManpower = totalManpower + change;
        if (newManpower < 0) { return false; }
        return true;
    }

    public bool TryChangeDeptFunds(Department dept, int change)
    {
        int newFunds = dept.GetFunds() + change;
        if (newFunds < 0) { return false; }
        return true;
    }

    public bool TryChangeDeptManpower(Department dept, int change)
    {
        int newManpower = dept.GetManpower() + change;
        if (newManpower < 0) { return false; }
        return true;
    }

    private void OrderManager_OnOrderChanged(object sender, System.EventArgs e)
    {
        UpdateResources();
    }

    public void ChangeDeptFunds(Department dept, int change) => dept.ChangeFunds(change);
    public void ChangeDeptManpower(Department dept, int change) => dept.ChangeManpower(change);
    public void UpdateResources()
    {
        totalFundsText.text = $"Total Funds: {totalFunds}";
        totalManpowerText.text = $"Total Manpower: {totalManpower}";
        deptFundsText.text = $"Dept Funds: NOT IMPLEMENTED";
        deptManpowerText.text = $"Dept Manpower: NEED TO FIND DEPT OF CURRENT PLAYER";
    }
    public void ChangeTotalFunds(int change) { totalFunds += change; UpdateResources(); }
    public void ChangeTotalManpower(int change) { totalManpower += change; UpdateResources(); }
    public int GetTotalFunds() {  return totalFunds; }

    public int GetTotalManPower() { return totalManpower; }

    public MapGridObject GetHomeNode() { return homeBaseNode; }
}

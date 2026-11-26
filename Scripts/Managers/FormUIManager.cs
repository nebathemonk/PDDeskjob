using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(UIShaker))]
public class FormUIManager : MonoBehaviour
{
    public static FormUIManager Instance;
    [SerializeField] TMP_InputField inputFunds;
    [SerializeField] TMP_Dropdown dropType;
    [SerializeField] TMP_InputField comment;
    [SerializeField] TextMeshProUGUI errorText;
    bool isLocked;

    private void Awake()
    {
        if(Instance !=null) { Destroy(this.gameObject); }
        Instance = this;
        string[] OrderTypes = Enum.GetNames(typeof(RequestType));
        dropType.ClearOptions();
        dropType.AddOptions(new List<string>(OrderTypes));
    }
    private void Start()
    {
        errorText.text = String.Empty; errorText.color=Color.white;
        isLocked = false;
    }
    bool ValidateForm()
    {
        if (!int.TryParse(inputFunds.text, out int value))
        {
            //inputFunds.text = "0";
            errorText.text = "No Amount entered";
            errorText.color = Color.red;
            GetComponent<UIShaker>().TriggerShake();
            return false;
        }
        if (comment.text == "What the request is for" || comment.text.Length < 1) 
        {
            comment.text = "N/A";
            errorText.text = "No comment entered";
            errorText.color = Color.red;
            GetComponent<UIShaker>().TriggerShake();
            return false;
        }
        if (dropType.value == 0)
        {
            //haven't selected from drop down
            errorText.text = "No type selected";
            errorText.color = Color.red;
            GetComponent<UIShaker>().TriggerShake();
            return false;
        }
        errorText.text = "Report Sent!";
        errorText.color = Color.green;
        return true;
    }

    public void CreateOrderFromForm()
    {
        if (!ValidateForm()) { return; }
        if (isLocked) { return; }
        LockForm(true);
        int value = int.Parse(inputFunds.text);
        RequestType type = (RequestType)dropType.value;
        string reason = comment.text;
        //Department dept = DepartmentManager.Instance.GetCurrentDepartment();
        RequestManager.Instance.CreateOrder(value, type, reason);
        Invoke("ClearForm", 1f);
    }

    void LockForm(bool Lock)
    {
        isLocked=Lock;
        EnableForm(!Lock);
    }

    private void OnEnable()
    {
        LockForm(false);

    }

    private void OnDisable()
    {
        ClearForm();
    }
    public void EnableForm(bool enabled)
    { 
        inputFunds.interactable = enabled;
        comment.interactable = enabled;
        dropType.interactable = enabled;
    }

    public void ClearError()
    {
        errorText.text = String.Empty;
        errorText.color = Color.white;
    }

    public void ClearForm()
    {
        errorText.text = String.Empty;
        errorText.color = Color.white;
        inputFunds.text= "0";
        dropType.value = 0;
        comment.text= String.Empty;
        gameObject.SetActive(false);
    }
}

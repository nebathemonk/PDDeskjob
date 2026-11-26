using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One of these per department in the lobby room UI. Wire OnClick -> OnClicked().</summary>
public class DepartmentSelectButton : MonoBehaviour
{
    [SerializeField] DepartmentType department;
    [SerializeField] Button button;
    [SerializeField] TextMeshProUGUI label;

    DepartmentSelection selection;

    void OnEnable()
    {
        selection = DepartmentSelection.Instance;
        if (selection != null) selection.OnSelectionChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (selection != null) selection.OnSelectionChanged -= Refresh;
    }

    public void OnClicked()
    {
        if (selection != null && selection.IsReady) selection.RequestToggle(department);
    }

    void Refresh()
    {
        // The selection object may spawn after this UI is enabled.
        if (selection == null)
        {
            selection = DepartmentSelection.Instance;
            if (selection != null) selection.OnSelectionChanged += Refresh;
        }

        if (selection == null || !selection.IsReady)
        {
            button.interactable = false;
            label.text = department.ToString();
            return;
        }

        ulong owner = selection.GetOwner(department);
        bool free = owner == DepartmentSelection.Unclaimed;
        bool mine = owner == NetworkManager.Singleton.LocalClientId;

        button.interactable = free || mine;
        label.text = free ? department.ToString()
                   : mine ? $"{department} (You)"
                   : $"{department} (Player {owner} - taken)";
    }
}

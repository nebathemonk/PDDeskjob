using UnityEngine;
using TMPro;

[RequireComponent(typeof(UIShaker))]
public class OrderUIObject : MonoBehaviour
{
    Request order;
    [SerializeField] TextMeshProUGUI orderValue;
    [SerializeField] TextMeshProUGUI orderComment;
    [SerializeField] TextMeshProUGUI orderType;
    [SerializeField] TextMeshProUGUI orderID;
    [SerializeField] TextMeshProUGUI department;

    public void Setup(Request newOrder)
    {
        order = newOrder;
        orderValue.text = order.value.ToString();
        orderType.text = order.requestType.ToString();
        orderID.text = order.retuestID.ToString();
        orderComment.text = order.comment;
        department.text = order.deptartment.ToString();
    }

    public Request GetOrder()
    {
        return order;
    }

    public void AddError(string comment) 
    {
        orderComment.text = comment+" "+orderComment.text; 
        orderComment.color = Color.red;
        GetComponent<UIShaker>().TriggerShake();
    }

    public void RejectButtonHit()
    {
        RequestManager.Instance.RejectOrder(order);
    }
    public void AcceptOrder()
    {
        RequestManager.Instance.AcceptOrder(order);
    }
}

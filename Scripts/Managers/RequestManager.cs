using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Profiling;

public class RequestManager : MonoBehaviour
{
    public static RequestManager Instance;
    int nextRequestID = 0;
    ObservableCollection<Request> requestList;
    [SerializeField] Transform requestHolder;
    [SerializeField] GameObject requestUIObjectPrefab;
    public event EventHandler OnRequestChanged;
    private void Awake()
    {
        if (Instance != null) { Destroy(this.gameObject); }
        Instance = this;
    }
    private void Start()
    {
        requestList = new ObservableCollection<Request>();
        requestList.CollectionChanged += OrderList_CollectionChanged;
        UpdateOrderList();
    }

    private void OnDestroy()
    {
        requestList.CollectionChanged -= OrderList_CollectionChanged;
    }

    private void OrderList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateOrderList();
    }

    void UpdateOrderList()
    {

        foreach (Transform t in requestHolder)
        {
            Destroy(t.gameObject);
        }
        for (int i = 0; i < requestList.Count; i++)
        {
            GameObject newOrderPrefab = Instantiate(requestUIObjectPrefab, requestHolder);
            newOrderPrefab.GetComponent<OrderUIObject>().Setup(requestList[i]);
        }
    }

    public void RejectOrder(Request order)
    {
        Debug.Log($"Order {order.retuestID} rejected");
        RemoveOrderFromOrderList(order);
        OnRequestChanged?.Invoke(this,EventArgs.Empty);
    }

    public void AcceptOrder(Request order)
    {
        var (valid, error) = ValidateOrder(order);
        if (!valid)
        {
            AddFeedback(order, error);
            return; 
        }
        ChargeOrder(order);
        CreditOrder(order);
        Debug.Log($"Order {order.retuestID} was accepted. HOORAY!");
        RemoveOrderFromOrderList(order);
        OnRequestChanged?.Invoke(this, EventArgs.Empty);
    }

    void ChargeOrder(Request order)
    {
        switch (order.requestType)
        {
            case RequestType.Funding:
                ResourceManager.Instance.ChangeTotalFunds(-order.value);
                break;
            case RequestType.Manpower:
                ResourceManager.Instance.ChangeTotalManpower(-order.value);
                break;
            case RequestType.None:
                break;
        }
    }

    void CreditOrder(Request order)
    {
        switch (order.requestType)
        {
            case RequestType.Funding:
                ResourceManager.Instance.ChangeDeptFunds(order.deptartment,order.value);
                break;
            case RequestType.Manpower:
                ResourceManager.Instance.ChangeDeptManpower(order.deptartment,order.value);
                break;
            case RequestType.None:
                break;
        }
    }

    (bool valid, string error) ValidateOrder(Request order)
    {
        bool valid = false;
        string error = String.Empty;
        switch (order.requestType)
        {
            case RequestType.Funding:
                valid= ResourceManager.Instance.TryChangeTotalFunds(-order.value);
                error = "Insufficient Funds";
                break;
            case RequestType.Manpower:
                valid = ResourceManager.Instance.TryChangeTotalManpower(-order.value);
                error = "Insufficient Manpower";
                break;
            case RequestType.None:
                error = "This request is for nothing";
                valid = false;
                break;
        }
        return (valid,error);
    }

    void RemoveOrderFromOrderList(Request order)
    {
        requestList.Remove(order);
    }

    public void CreateOrder(int value, RequestType type, string comment)
    {
        Request newOrder = new Request(value, type, comment, nextRequestID,null);
        nextRequestID++;
        requestList.Add(newOrder);
        //Debug.Log($"Created order {newOrder.OrderID}: funds- {newOrder.FundCost} manpower- {newOrder.ManpowerCost}");
    }

    void AddFeedback(Request order, string error)
    {
        OrderUIObject orderGO = GetOrderUIObjectByOrder(order);
        orderGO.AddError(error);
    }

    public Request GetOrderByOrderID(int orderID)
    {
        for (int i = 0; i < requestList.Count; i++)
        {
            if (requestList[i].retuestID== orderID) { return  requestList[i]; }
        }
        return null;
    }

    public OrderUIObject GetOrderUIObjectByOrder(Request order)
    {
        foreach (Transform obj in requestHolder)
        {
            if(obj.TryGetComponent<OrderUIObject>(out OrderUIObject OrderObject))
            {
                if (OrderObject.GetOrder() == order) { return OrderObject; }
            }
        }
        return null;
    }

}

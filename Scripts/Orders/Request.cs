using UnityEngine;

public class Request
{
    public int value;
    public RequestType requestType;
    public string comment;
    public int retuestID;
    public Department deptartment;
    public Request(int newValue, RequestType type,string newcomment, int orderID, Department deptartment)
    {
        value = newValue;
        requestType = type;
        comment = newcomment;
        retuestID = orderID;
        this.deptartment = deptartment;
    }
}

public enum RequestType
{
    None,Funding,Manpower
}
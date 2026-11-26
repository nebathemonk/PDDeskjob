using NUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MapGridObject : MonoBehaviour
{
    Vector2 location;
    [SerializeField] Color color = Color.white;
    [SerializeField] string label = string.Empty;
    [SerializeField] MapGridObject[] startingConnectionPoints;
    [SerializeField] List<Connection> connectionList;
    [SerializeField]TextMeshProUGUI labelText;
    [SerializeField]MeshRenderer meshRenderer;
    [SerializeField] GameObject ConnectionPrefab;
    public static Action<MapGridObject> NodeClicked;
    public void Awake()
    {
        connectionList = new List<Connection>();
        MapGridObject thisMGO = GetComponent<MapGridObject>();
        foreach(MapGridObject mgo in startingConnectionPoints)
        {
            Connection newCon = Instantiate(ConnectionPrefab, this.transform).GetComponent<Connection>();
            newCon.Setup(thisMGO,mgo);
            AddConnection(newCon);
        }

    }

    private void Start()
    {
        SetColor(this.color);
        SetLabel(this.label);
    }

    public void OnNodeClicked()
    {
        //activates the node depending on what else we are trying to do
        //Color ncolor = new Color(Random.Range(0, 255)/255f, Random.Range(0, 255)/255f, Random.Range(0, 255)/255f);
        //SetColor(ncolor);
        //Debug.Log($"Node {location.x},{location.y} clicked");
        NodeClicked?.Invoke(this);
    }

    public void SetLocation(Vector2 newLoc)
    {
        transform.position = newLoc;
    }

    public void SetColor(Color color)
    {
        meshRenderer.material.color= color;
    }

    public void SetLabel(string label)
    {
        labelText.text = label;
    }

    public void AddConnection(Connection newConnection)
    {
        connectionList.Add(newConnection);
    }

    public void RemoveConnection(Connection connection)
    {
        connectionList.Remove(connection);
    }

    public Connection[] GetAllConnections() { return connectionList.ToArray(); }

    public Connection TryGetConnectionTo(MapGridObject to)
    {
        foreach(var c in this.connectionList)
        {
            if (c.GetEnd() == to)
            {
                return c;
            }
        }
        return null;
    }

    public override string ToString()
    {
        return labelText.text;
    }
    public Vector2 GetLocation() {  return location; }
}

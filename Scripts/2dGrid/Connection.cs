using NUnit;
using UnityEngine;

public class Connection : MonoBehaviour
{
    [SerializeField] MapGridObject start;
    [SerializeField] MapGridObject end;
    [SerializeField] int cost = 10;
    LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    public void Setup(MapGridObject start, MapGridObject end, int cost = 10)
    {
        this.start = start;
        this.end = end;
        this.cost = cost;

        lineRenderer.SetPosition(0, new Vector3(start.transform.position.x, start.transform.position.y, start.transform.position.z + 0.01f));
        lineRenderer.SetPosition(1, new Vector3(end.transform.position.x, end.transform.position.y, end.transform.position.z + 0.01f));
    }

    public MapGridObject GetOther(MapGridObject node)
    {
        if (node == start) return end;
        if (node == end) return start;
        return null;
    }
    public MapGridObject GetStart() { return start; }
    public MapGridObject GetEnd() { return end; }

    public int GetCost() { return cost; }

    public void ChangeCost(int change) { if (cost + change < 1) { cost = 0; return; } cost += change; }
    public void SetCost(int newCost) { cost=newCost; }
}

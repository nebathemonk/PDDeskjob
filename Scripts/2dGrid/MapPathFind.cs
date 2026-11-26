using NUnit;
using System;
using System.Collections.Generic;
using Unity.GraphToolkit.Editor;
using Unity.VectorGraphics;
using UnityEngine;

public class MapPathFind : MonoBehaviour
{
    public static MapPathFind Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); }
        Instance = this;

    }

    public static List<MapGridObject> FindPath(MapGridObject start, MapGridObject goal)
    {
        List<MapPathNode> open = new();
        HashSet<MapGridObject> closed = new HashSet<MapGridObject>();
        MapPathNode startNode = new() { Node = start, GCost = 0, HCost = Heuristic(start, goal) };
        open.Add(startNode);

        while (open.Count > 0)
        {
            MapPathNode current = open[0];
            foreach (MapPathNode node in open)
            {
                if (node.FCost < current.FCost) { current = node; }
            }
            if (current.Node == goal) { return BuildPath(current); }
            open.Remove(current);
            closed.Add(current.Node);

            foreach (Connection connection in current.Node.GetAllConnections())
            {
                if (!connection.enabled) { continue; }
                MapGridObject neighbour = connection.GetOther(current.Node);
                if (closed.Contains(neighbour)) {  continue; }

                int newCost = current.GCost + connection.GetCost();
                MapPathNode existing = open.Find(x=>x.Node== neighbour);
                if (existing == null)
                {
                    existing = new MapPathNode
                    {
                        Node = neighbour,
                        Parent = current,
                        GCost = newCost,
                        HCost = Heuristic(neighbour, goal)
                    };
                    open.Add(existing);
                }
                else if(newCost < existing.GCost){ ///NOT SURE IF THIS IS THE BEST COST TIE BREAKER
                    existing.GCost = newCost;
                    existing.Parent = current;
                }
            }
        }
        return null;
    }
private static List<MapGridObject> BuildPath(MapPathNode endNode)
    {
        List<MapGridObject> path = new List<MapGridObject>();
        MapPathNode current = endNode;
        while (current != null) 
        {
            path.Add(current.Node);
            current = current.Parent;
        }
        path.Reverse();
        return path;
    }

    private static int Heuristic(MapGridObject a, MapGridObject b)
    {
        return Mathf.RoundToInt(Vector3.Distance(a.transform.position, b.transform.position));
    }
}

class MapPathNode
{
    public MapGridObject Node;
    public MapPathNode Parent;
    public int GCost;
    public int HCost;
    public int FCost => GCost + HCost;
}

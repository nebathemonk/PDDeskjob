using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MapMovable : NetworkBehaviour
{
    MapGridObject currentNode;
    [SerializeField] List<MapGridObject> currentPath;
    Connection currentConnection;
    int remainingConnectionCost;
    int pathIndex=0;
    [SerializeField] int speed = 3;
    float moveTimer = 0;
    bool moving;

    private void Awake()
    {
        moving = false;
        currentPath =  new List<MapGridObject>(); 
    }

    private void FixedUpdate()
    {
        if (!moving) { return; }
        moveTimer++;
        if (moveTimer > 60){
            Move();
            moveTimer = 0;
        }
        if (currentConnection != null)
        {
            ////////////////LOOK AT NEXT NODE
            //float lookAngle = Vector3.Angle(currentConnection.GetEnd().transform.position, currentConnection.GetStart().transform.position);
            transform.LookAt(currentConnection.GetEnd().transform, Vector3.forward);
        }
    }

    public void Move()
    {
        int movementLeft = speed;
        while (movementLeft > 0)
        {
            if (remainingConnectionCost > movementLeft)
            {
                remainingConnectionCost -= movementLeft;
                break;
            }
            movementLeft -= remainingConnectionCost;
            ArriveAtNextNode();

            if (!moving) { break; }
            remainingConnectionCost = currentConnection.GetCost();
        }

        float t = 1f - ((float)remainingConnectionCost / currentConnection.GetCost());
        transform.position = Vector3.Lerp(currentConnection.GetStart().transform.position, currentConnection.GetEnd().transform.position, t);
        transform.position += new Vector3(0, 0, -0.2f);
    }

    public void SetPath(List<MapGridObject> path)
    {
        pathIndex = 0;
        currentPath = path;
        currentNode = currentPath[pathIndex];
        currentConnection = currentNode.TryGetConnectionTo(currentPath[pathIndex + 1]);
        transform.position = currentNode.transform.position;
        moving = true;
    }

    private void ArriveAtNextNode()
    {
        if (pathIndex < currentPath.Count-1)
        {
            pathIndex++;
            currentConnection = currentNode.TryGetConnectionTo(currentPath[pathIndex]);
            currentNode = currentPath[pathIndex];

        }
        else
        {
            moving = false;
        }
    }
}
